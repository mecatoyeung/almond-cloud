using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Almond.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("/api/test")]
        public IActionResult Get()
        {
            return Ok(new { message = "Test successful!" });
        }

        [Authorize]
        [HttpGet("/api/test/authorized")]
        public IActionResult GetAuthorized()
        {
            return Ok(new { message = "Test Authorized successful!" });
        }
    }

    
}