namespace EventManagement.Core.Entities {
    public class Booking {
        public int BookingID { get; set; }
        public int UserID { get; set; }
        public int SlotID { get; set; }
        public decimal TotalPrice { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public User User { get; set; }
        public Slot Slot { get; set; }
        public Payment Payment { get; set; }
    }
}
