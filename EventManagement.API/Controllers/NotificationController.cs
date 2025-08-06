using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : ControllerBase {
        private readonly NotificationService _notificationService;
        public NotificationController(NotificationService notificationService) { _notificationService = notificationService; }

        [HttpGet]
        public async Task<IActionResult> GetMyNotifications() {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var notifications = await _notificationService.GetUserNotifications(userId);
            return Ok(notifications);
        }
        // Send notification endpoint
    }
}
