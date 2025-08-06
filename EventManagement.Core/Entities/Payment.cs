namespace EventManagement.Core.Entities {
    public class Payment {
        public int PaymentID { get; set; }
        public int BookingID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; }
        public string TransactionID { get; set; }
        public string Status { get; set; }
        public DateTime PaidAt { get; set; }
        public Booking Booking { get; set; }
    }
}
