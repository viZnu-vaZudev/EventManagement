namespace EventManagement.Core.Entities {
    public class Notification {
        public int NotificationID { get; set; }
        public int UserID { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime SentAt { get; set; }
        public User User { get; set; }
    }
}
