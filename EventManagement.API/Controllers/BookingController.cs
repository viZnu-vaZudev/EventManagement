using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingController : ControllerBase {
        private readonly BookingService _bookingService;
        public BookingController(BookingService bookingService) { _bookingService = bookingService; }

        [HttpGet]
        public async Task<IActionResult> GetMyBookings() {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var bookings = await _bookingService.GetUserBookings(userId);
            return Ok(bookings);
        }
        // Create, Cancel booking endpoints
    }
}
