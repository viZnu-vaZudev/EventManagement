namespace EventManagement.Core.Entities {
    public class Venue {
        public int VenueID { get; set; }
        public int OwnerID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public double Lat { get; set; }
        public double Long { get; set; }
        public string ContactNumber { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public User Owner { get; set; }
        public ICollection<VenueActivity> VenueActivities { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<Membership> Memberships { get; set; }
    }
}
