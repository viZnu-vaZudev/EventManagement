using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class VenueController : ControllerBase {
        private readonly VenueService _venueService;
        public VenueController(VenueService venueService) { _venueService = venueService; }

        [HttpGet]
        public async Task<IActionResult> GetVenues() {
            var venues = await _venueService.GetVenues();
            return Ok(venues);
        }

        [HttpGet("{venueId}")]
        public async Task<IActionResult> GetVenueDetails(int venueId) {
            var venue = await _venueService.GetVenueDetails(venueId);
            if (venue == null) return NotFound();
            return Ok(venue);
        }
        // Add, Edit, Delete endpoints for Admin
    }
}
