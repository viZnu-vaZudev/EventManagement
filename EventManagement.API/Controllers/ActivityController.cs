using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class ActivityController : ControllerBase {
        private readonly ActivityService _activityService;
        public ActivityController(ActivityService activityService) { _activityService = activityService; }

        [HttpGet]
        public async Task<IActionResult> GetActivities() {
            var activities = await _activityService.GetActivities();
            return Ok(activities);
        }
        // CRUD endpoints for Admin
    }
}
