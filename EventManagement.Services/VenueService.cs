using EventManagement.Core.Entities;
using EventManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Services {
    public class VenueService {
        private readonly AppDbContext _db;
        public VenueService(AppDbContext db) { _db = db; }

        public async Task<List<Venue>> GetVenues() => await _db.Venues.Include(v => v.VenueActivities).ToListAsync();
        public async Task<Venue?> GetVenueDetails(int venueId) => await _db.Venues.Include(v => v.VenueActivities).FirstOrDefaultAsync(v => v.VenueID == venueId);
        // Add, Edit, Delete for Admin
    }
}
