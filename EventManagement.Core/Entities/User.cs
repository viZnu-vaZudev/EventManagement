namespace EventManagement.Core.Entities {
    public enum UserRole { User, Admin, SuperAdmin }
    public class User {
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Membership> Memberships { get; set; }
        public ICollection<Notification> Notifications { get; set; }
    }
}
