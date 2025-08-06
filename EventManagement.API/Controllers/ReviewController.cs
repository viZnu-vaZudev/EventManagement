using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReviewController : ControllerBase {
        private readonly ReviewService _reviewService;
        public ReviewController(ReviewService reviewService) { _reviewService = reviewService; }

        [HttpGet("venue/{venueId}")]
        public async Task<IActionResult> GetReviewsByVenue(int venueId) {
            var reviews = await _reviewService.GetReviewsByVenue(venueId);
            return Ok(reviews);
        }
        // Add review endpoint
    }
}
