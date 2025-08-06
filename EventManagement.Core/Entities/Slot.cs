namespace EventManagement.Core.Entities {
    public class Slot {
        public int SlotID { get; set; }
        public int VAID { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsBooked { get; set; }
        public VenueActivity VenueActivity { get; set; }
        public ICollection<Booking> Bookings { get; set; }
    }
}
