using EventManagement.Core.Entities;
using EventManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Services {
    public class NotificationService {
        private readonly AppDbContext _db;
        public NotificationService(AppDbContext db) { _db = db; }

        public async Task<List<Notification>> GetUserNotifications(int userId) => await _db.Notifications.Where(n => n.UserID == userId).ToListAsync();
        public async Task<Notification?> SendNotification(Notification notification) {
            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();
            return notification;
        }
    }
}
