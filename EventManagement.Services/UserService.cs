using EventManagement.Core.Entities;
using EventManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Services {
    public class UserService {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db) { _db = db; }

        public async Task<User?> GetProfile(int userId) => await _db.Users.FindAsync(userId);
        public async Task<User?> UpdateProfile(int userId, string name, string phone) {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return null;
            user.Name = name;
            user.Phone = phone;
            await _db.SaveChangesAsync();
            return user;
        }
    }
}
