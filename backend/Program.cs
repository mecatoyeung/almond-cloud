using System.Security.Claims;
using System.Text.Json;
using Almond.Backend.Data;
using Almond.Backend.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.MicrosoftAccount;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDataProtection();
var authenticationBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = "External";
})
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie("External");

var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    authenticationBuilder.AddGoogle("Google", options =>
    {
        builder.Configuration.GetSection("Authentication:Google").Bind(options);
        options.SignInScheme = "External";
    });
}

var microsoftClientId = builder.Configuration["Authentication:Microsoft:ClientId"];
var microsoftClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"];
if (!string.IsNullOrWhiteSpace(microsoftClientId) && !string.IsNullOrWhiteSpace(microsoftClientSecret))
{
    authenticationBuilder.AddMicrosoftAccount("Microsoft", options =>
    {
        builder.Configuration.GetSection("Authentication:Microsoft").Bind(options);
        options.SignInScheme = "External";
    });
}

var githubClientId = builder.Configuration["Authentication:GitHub:ClientId"];
var githubClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"];
if (!string.IsNullOrWhiteSpace(githubClientId) && !string.IsNullOrWhiteSpace(githubClientSecret))
{
    authenticationBuilder.AddOAuth("GitHub", options =>
    {
        builder.Configuration.GetSection("Authentication:GitHub").Bind(options);
        options.SignInScheme = "External";
        options.CallbackPath = "/signin-github";
        options.AuthorizationEndpoint = "https://github.com/login/oauth/authorize";
        options.TokenEndpoint = "https://github.com/login/oauth/access_token";
        options.UserInformationEndpoint = "https://api.github.com/user";
        options.Scope.Add("read:user");
        options.Scope.Add("user:email");
        options.SaveTokens = true;

        options.Events = new OAuthEvents
        {
            OnCreatingTicket = async context =>
            {
                var userInfoRequest = new HttpRequestMessage(HttpMethod.Get, context.Options.UserInformationEndpoint);
                userInfoRequest.Headers.Accept.ParseAdd("application/json");
                userInfoRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", context.AccessToken);
                userInfoRequest.Headers.UserAgent.ParseAdd("almond-backend");

                using var userInfoResponse = await context.Backchannel.SendAsync(
                    userInfoRequest,
                    HttpCompletionOption.ResponseHeadersRead,
                    context.HttpContext.RequestAborted);

                userInfoResponse.EnsureSuccessStatusCode();
                await using var userStream = await userInfoResponse.Content.ReadAsStreamAsync(context.HttpContext.RequestAborted);
                using var userDocument = await JsonDocument.ParseAsync(userStream, cancellationToken: context.HttpContext.RequestAborted);

                if (userDocument.RootElement.TryGetProperty("id", out var idValue) && idValue.ValueKind != JsonValueKind.Null)
                {
                    context.Identity!.AddClaim(new Claim(ClaimTypes.NameIdentifier, idValue.ToString()));
                }

                if (userDocument.RootElement.TryGetProperty("login", out var loginValue))
                {
                    var login = loginValue.GetString();
                    if (!string.IsNullOrWhiteSpace(login))
                    {
                        context.Identity!.AddClaim(new Claim(ClaimTypes.Name, login));
                    }
                }

                if (userDocument.RootElement.TryGetProperty("email", out var emailFromProfile))
                {
                    var profileEmail = emailFromProfile.GetString();
                    if (!string.IsNullOrWhiteSpace(profileEmail))
                    {
                        context.Identity!.AddClaim(new Claim(ClaimTypes.Email, profileEmail));
                    }
                }

                if (!context.Identity!.HasClaim(claim => claim.Type == ClaimTypes.Email))
                {
                    var emailsRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user/emails");
                    emailsRequest.Headers.Accept.ParseAdd("application/json");
                    emailsRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", context.AccessToken);
                    emailsRequest.Headers.UserAgent.ParseAdd("almond-backend");

                    using var emailsResponse = await context.Backchannel.SendAsync(
                        emailsRequest,
                        HttpCompletionOption.ResponseHeadersRead,
                        context.HttpContext.RequestAborted);

                    emailsResponse.EnsureSuccessStatusCode();
                    await using var emailsStream = await emailsResponse.Content.ReadAsStreamAsync(context.HttpContext.RequestAborted);
                    using var emailsDocument = await JsonDocument.ParseAsync(emailsStream, cancellationToken: context.HttpContext.RequestAborted);

                    foreach (var email in emailsDocument.RootElement.EnumerateArray())
                    {
                        var isPrimary = email.TryGetProperty("primary", out var primary) && primary.GetBoolean();
                        var isVerified = email.TryGetProperty("verified", out var verified) && verified.GetBoolean();

                        if (isPrimary && isVerified && email.TryGetProperty("email", out var emailValue))
                        {
                            var address = emailValue.GetString();
                            if (!string.IsNullOrWhiteSpace(address))
                            {
                                context.Identity.AddClaim(new Claim(ClaimTypes.Email, address));
                            }

                            break;
                        }
                    }
                }
            }
        };
    });
}

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 4, 0)),
        mysqlOptions => mysqlOptions.SchemaBehavior(MySqlSchemaBehavior.Ignore)));

builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

await InitializeDatabaseWithRetryAsync(app.Services, app.Logger);

var aspnetcoreUrls = builder.Configuration["ASPNETCORE_URLS"];
var hasHttpsEndpoint = !string.IsNullOrWhiteSpace(aspnetcoreUrls)
    && aspnetcoreUrls.Contains("https://", StringComparison.OrdinalIgnoreCase);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (hasHttpsEndpoint)
{
    app.UseHttpsRedirection();
}

app.Run();

static async Task InitializeDatabaseWithRetryAsync(IServiceProvider services, ILogger logger)
{
    const int maxRetries = 20;

    for (var attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            using var scope = services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await dbContext.Database.EnsureCreatedAsync();
            return;
        }
        catch (Exception ex) when (attempt < maxRetries)
        {
            logger.LogWarning(ex, "Database initialization failed on attempt {Attempt}/{MaxRetries}. Retrying...", attempt, maxRetries);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }

    using var finalScope = services.CreateScope();
    var finalContext = finalScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await finalContext.Database.EnsureCreatedAsync();
}