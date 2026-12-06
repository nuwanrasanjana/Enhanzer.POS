using Enhanzer.POS.Application.DTOs;
using Enhanzer.POS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Enhanzer.POS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var result = await _authService.LoginAsync(request);
            if (result.StatusCode == 200)
            {
                HttpContext.Session.SetString("IsAuthenticated", "true");
            }
            else
            {
                HttpContext.Session.Clear();
            }
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("session")]
        public IActionResult CheckSession()
        {
            var isAuthenticated =
                HttpContext.Session.GetString("IsAuthenticated") == "true";

            if (!isAuthenticated)
            {
                return Unauthorized(new
                {
                    StatusCode = 401,
                    Message = "User is not authenticated."
                });
            }
            return Ok(new
            {
                StatusCode = 200,
                Message = "User is authenticated."
            });
        }
    }
}
