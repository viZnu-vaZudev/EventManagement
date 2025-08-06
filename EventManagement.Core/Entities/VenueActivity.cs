namespace EventManagement.Core.Entities {
    public class VenueActivity {
        public int VAID { get; set; }
        public int VenueID { get; set; }
        public int ActivityID { get; set; }
        public decimal PricePerHour { get; set; }
        public int Capacity { get; set; }
        public DateTime CreatedAt { get; set; }
        public Venue Venue { get; set; }
        public Activity Activity { get; set; }
        public ICollection<Slot> Slots { get; set; }
    }
}
