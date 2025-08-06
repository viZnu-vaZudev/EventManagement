namespace EventManagement.Core.Entities {
    public class Activity {
        public int ActivityID { get; set; }
        public string Name { get; set; }
        public string IconURL { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<VenueActivity> VenueActivities { get; set; }
    }
}
