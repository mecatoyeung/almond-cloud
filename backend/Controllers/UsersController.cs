using System.Security.Claims;
using Almond.Backend.Contracts;
using Almond.Backend.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace Almond.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    private static readonly Dictionary<string, string> OAuthSchemes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["google"] = "Google",
        ["microsoft"] = "Microsoft",
        ["github"] = "GitHub"
    };

    public UsersController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    [HttpGet("/api/oauth/{provider}/start")]
    public IActionResult StartOAuth([FromRoute] string provider, [FromQuery] string? returnUrl)
    {
        if (!TryGetOAuthScheme(provider, out var scheme))
        {
            return BadRequest(new { message = "Unsupported OAuth provider." });
        }

        var clientId = _configuration[$"Authentication:{scheme}:ClientId"];
        var clientSecret = _configuration[$"Authentication:{scheme}:ClientSecret"];
        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
        {
            return BadRequest(new
            {
                message = $"OAuth provider '{scheme}' is not configured. Set Authentication:{scheme}:ClientId and Authentication:{scheme}:ClientSecret."
            });
        }

        var callbackUrl = Url.ActionLink(nameof(CompleteOAuth), values: new { provider })
            ?? throw new InvalidOperationException("Failed to create OAuth callback URL.");

        var authProperties = new AuthenticationProperties
        {
            RedirectUri = callbackUrl
        };
        authProperties.Items["returnUrl"] = ResolveFrontendReturnUrl(returnUrl);
        authProperties.Items["provider"] = provider;

        return Challenge(authProperties, scheme);
    }

    [HttpGet("/api/oauth/{provider}/callback")]
    public async Task<IActionResult> CompleteOAuth([FromRoute] string provider)
    {
        var returnUrl = ResolveFrontendReturnUrl(null);

        if (!TryGetOAuthScheme(provider, out var scheme))
        {
            return Redirect(returnUrl);
        }

        var authResult = await HttpContext.AuthenticateAsync("External");
        if (!authResult.Succeeded || authResult.Principal is null)
        {
            return Redirect(returnUrl);
        }

        returnUrl = authResult.Properties?.Items.TryGetValue("returnUrl", out var desiredReturnUrl) == true
            ? ResolveFrontendReturnUrl(desiredReturnUrl)
            : returnUrl;

        var principal = authResult.Principal;
        var providerUserId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(providerUserId))
        {
            await HttpContext.SignOutAsync("External");
            return Redirect(returnUrl);
        }

        var email = principal.FindFirstValue(ClaimTypes.Email);
        var displayName = principal.FindFirstValue(ClaimTypes.Name);

        var user = await _userManager.FindByLoginAsync(scheme, providerUserId);
        if (user is null && !string.IsNullOrWhiteSpace(email))
        {
            user = await _userManager.FindByEmailAsync(email);
        }

        if (user is null)
        {
            var fallbackUserName = $"{provider}_{providerUserId}";

            user = new ApplicationUser
            {
                UserName = !string.IsNullOrWhiteSpace(email) ? email : fallbackUserName,
                Email = email,
                EmailConfirmed = !string.IsNullOrWhiteSpace(email)
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                await HttpContext.SignOutAsync("External");
                return Redirect(returnUrl);
            }
        }

        var currentLogins = await _userManager.GetLoginsAsync(user);
        if (currentLogins.All(login =>
                !string.Equals(login.LoginProvider, scheme, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(login.ProviderKey, providerUserId, StringComparison.Ordinal)))
        {
            var addLoginResult = await _userManager.AddLoginAsync(user, new UserLoginInfo(scheme, providerUserId, scheme));
            if (!addLoginResult.Succeeded)
            {
                await HttpContext.SignOutAsync("External");
                return Redirect(returnUrl);
            }
        }

        var appClaims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? providerUserId)
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            appClaims.Add(new Claim(ClaimTypes.Email, user.Email));
        }

        var appIdentity = new ClaimsIdentity(appClaims, CookieAuthenticationDefaults.AuthenticationScheme);
        var appPrincipal = new ClaimsPrincipal(appIdentity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, appPrincipal);

        await HttpContext.SignOutAsync("External");
        return Redirect(returnUrl);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return Conflict(new { message = "User already exists." });
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        return Ok(new { message = "User created successfully." });
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return NotFound(new { message = "User not found." });
        }

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        return Ok(new { message = "Password changed successfully." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return NotFound(new { message = "User not found." });
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);

        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        return Ok(new { message = "Password reset successfully." });
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteUser([FromBody] DeleteUserRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return NotFound(new { message = "User not found." });
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        return Ok(new { message = "User deleted successfully." });
    }

    private bool TryGetOAuthScheme(string provider, out string scheme)
    {
        return OAuthSchemes.TryGetValue(provider, out scheme!);
    }

    private string ResolveFrontendReturnUrl(string? returnUrl)
    {
        var frontendSignInCompletedUrl = _configuration["Frontend:SignInCompletedUrl"];

        var defaultUrl = frontendSignInCompletedUrl;
        if (string.IsNullOrWhiteSpace(defaultUrl) && !string.IsNullOrWhiteSpace(frontendSignInCompletedUrl))
        {
            defaultUrl = $"{frontendSignInCompletedUrl.TrimEnd('/')}";
        }

        defaultUrl ??= "http://localhost:3000/workspace";

        if (string.IsNullOrWhiteSpace(returnUrl))
        {
            return defaultUrl;
        }

        if (!Uri.TryCreate(returnUrl, UriKind.Absolute, out var parsedUri))
        {
            return defaultUrl;
        }

        var isHttp = string.Equals(parsedUri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
            || string.Equals(parsedUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

        return isHttp ? returnUrl : defaultUrl;
    }
}
