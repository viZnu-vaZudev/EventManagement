using EventManagement.Core.Entities;
using EventManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Services {
    public class BookingService {
        private readonly AppDbContext _db;
        public BookingService(AppDbContext db) { _db = db; }

        public async Task<List<Booking>> GetUserBookings(int userId) => await _db.Bookings.Where(b => b.UserID == userId).ToListAsync();
        public async Task<Booking?> CreateBooking(Booking booking) {
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
            return booking;
        }
        // Cancel booking, etc.
    }
}
