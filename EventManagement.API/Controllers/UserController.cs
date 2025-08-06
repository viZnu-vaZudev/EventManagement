using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase {
        private readonly UserService _userService;
        public UserController(UserService userService) { _userService = userService; }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile() {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _userService.GetProfile(userId);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest req) {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _userService.UpdateProfile(userId, req.Name, req.Phone);
            if (user == null) return NotFound();
            return Ok(user);
        }
    }
    public class UpdateProfileRequest {
        public string Name { get; set; }
        public string Phone { get; set; }
    }
}
