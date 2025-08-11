using ArtisanConnect.API.DTOs;
using ArtisanConnect.API.Models;
using ArtisanConnect.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ArtisanConnect.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto request)
        {
            var results = await _authService.RegisterAsync(request);
            if (!results.Success && results.Error.IsNullOrEmpty()) return BadRequest(new { results.Error });
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromQuery] string email, [FromQuery] string password)
        {
            var (success, token, error) = await _authService.LoginAsync(email, password);
            if (!success) return Unauthorized(new { error });
            return Ok(new { token });
        }
    }
}
