using EventManagement.Core.Entities;
using EventManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase {
        private readonly AuthService _authService;
        public AuthController(AuthService authService) {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req) {
            var user = await _authService.Register(req.Name, req.Email, req.Phone, req.Password);
            if (user == null) return BadRequest("Email already exists");
            var token = _authService.GenerateJwtToken(user);
            return Ok(new { user, token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req) {
            var user = await _authService.Login(req.Email, req.Password);
            if (user == null) return Unauthorized();
            var token = _authService.GenerateJwtToken(user);
            return Ok(new { user, token });
        }
    }

    public class RegisterRequest {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
    }
    public class LoginRequest {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
