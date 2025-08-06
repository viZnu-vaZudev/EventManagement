using EventManagement.Core.Entities;
using EventManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Services {
    public class MembershipService {
        private readonly AppDbContext _db;
        public MembershipService(AppDbContext db) { _db = db; }

        public async Task<List<Membership>> GetUserMemberships(int userId) => await _db.Memberships.Where(m => m.UserID == userId).ToListAsync();
        public async Task<Membership?> BuyMembership(Membership membership) {
            _db.Memberships.Add(membership);
            await _db.SaveChangesAsync();
            return membership;
        }
    }
}
