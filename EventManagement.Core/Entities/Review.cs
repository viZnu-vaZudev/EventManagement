namespace EventManagement.Core.Entities {
    public class Review {
        public int ReviewID { get; set; }
        public int UserID { get; set; }
        public int VenueID { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public User User { get; set; }
        public Venue Venue { get; set; }
    }
}
