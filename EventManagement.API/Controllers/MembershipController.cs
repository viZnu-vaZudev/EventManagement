using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MembershipController : ControllerBase {
        private readonly MembershipService _membershipService;
        public MembershipController(MembershipService membershipService) { _membershipService = membershipService; }

        [HttpGet]
        public async Task<IActionResult> GetMyMemberships() {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var memberships = await _membershipService.GetUserMemberships(userId);
            return Ok(memberships);
        }
        // Buy membership endpoint
    }
}
