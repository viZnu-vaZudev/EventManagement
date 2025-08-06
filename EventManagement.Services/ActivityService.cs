using EventManagement.Core.Entities;
using EventManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Services {
    public class ActivityService {
        private readonly AppDbContext _db;
        public ActivityService(AppDbContext db) { _db = db; }

        public async Task<List<Activity>> GetActivities() => await _db.Activities.ToListAsync();
        // CRUD for Admin
    }
}
