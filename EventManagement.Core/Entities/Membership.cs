namespace EventManagement.Core.Entities {
    public class Membership {
        public int MembershipID { get; set; }
        public int UserID { get; set; }
        public int VenueID { get; set; }
        public string PlanName { get; set; }
        public decimal Price { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public User User { get; set; }
        public Venue Venue { get; set; }
    }
}
