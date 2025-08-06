using EventManagement.Core.Entities;
using EventManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Services {
    public class ReviewService {
        private readonly AppDbContext _db;
        public ReviewService(AppDbContext db) { _db = db; }

        public async Task<List<Review>> GetReviewsByVenue(int venueId) => await _db.Reviews.Where(r => r.VenueID == venueId).ToListAsync();
        public async Task<Review?> AddReview(Review review) {
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();
            return review;
        }
    }
}
