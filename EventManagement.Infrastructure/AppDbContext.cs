using Microsoft.EntityFrameworkCore;
using EventManagement.Core.Entities;

namespace EventManagement.Infrastructure {
    public class AppDbContext : DbContext {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<User> Users { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<VenueActivity> VenueActivities { get; set; }
        public DbSet<Slot> Slots { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            // User-Venue (Owner)
            modelBuilder.Entity<Venue>()
                .HasOne(v => v.Owner)
                .WithMany()
                .HasForeignKey(v => v.OwnerID)
                .OnDelete(DeleteBehavior.Restrict);

            // VenueActivity
            modelBuilder.Entity<VenueActivity>()
                .HasOne(va => va.Venue)
                .WithMany(v => v.VenueActivities)
                .HasForeignKey(va => va.VenueID);
            modelBuilder.Entity<VenueActivity>()
                .HasOne(va => va.Activity)
                .WithMany(a => a.VenueActivities)
                .HasForeignKey(va => va.ActivityID);

            // VenueActivity PK
            modelBuilder.Entity<VenueActivity>()
                .HasKey(va => va.VAID);

            // Slot
            modelBuilder.Entity<Slot>()
                .HasOne(s => s.VenueActivity)
                .WithMany(va => va.Slots)
                .HasForeignKey(s => s.VAID);

            // Booking
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserID);
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Slot)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.SlotID);
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Payment)
                .WithOne(p => p.Booking)
                .HasForeignKey<Payment>(p => p.BookingID);

            // Review
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserID);
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Venue)
                .WithMany(v => v.Reviews)
                .HasForeignKey(r => r.VenueID);

            // Membership
            modelBuilder.Entity<Membership>()
                .HasOne(m => m.User)
                .WithMany(u => u.Memberships)
                .HasForeignKey(m => m.UserID);
            modelBuilder.Entity<Membership>()
                .HasOne(m => m.Venue)
                .WithMany(v => v.Memberships)
                .HasForeignKey(m => m.VenueID);

            // Notification
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserID);

            // Data Seeding
            modelBuilder.Entity<Activity>().HasData(
                new Activity { ActivityID = 1, Name = "Football", IconURL = "", CreatedAt = DateTime.UtcNow },
                new Activity { ActivityID = 2, Name = "Cricket", IconURL = "", CreatedAt = DateTime.UtcNow },
                new Activity { ActivityID = 3, Name = "Badminton", IconURL = "", CreatedAt = DateTime.UtcNow },
                new Activity { ActivityID = 4, Name = "Swimming", IconURL = "", CreatedAt = DateTime.UtcNow },
                new Activity { ActivityID = 5, Name = "Gym", IconURL = "", CreatedAt = DateTime.UtcNow }
            );
            modelBuilder.Entity<User>().HasData(
                new User { UserID = 1, Name = "Super Admin", Email = "superadmin@demo.com", Phone = "9999999999", PasswordHash = "", Role = UserRole.SuperAdmin, CreatedAt = DateTime.UtcNow },
                new User { UserID = 2, Name = "Admin One", Email = "admin1@demo.com", Phone = "8888888888", PasswordHash = "", Role = UserRole.Admin, CreatedAt = DateTime.UtcNow },
                new User { UserID = 3, Name = "User One", Email = "user1@demo.com", Phone = "7777777777", PasswordHash = "", Role = UserRole.User, CreatedAt = DateTime.UtcNow }
                // ...add more users up to 20
            );
            modelBuilder.Entity<Venue>().HasData(
                new Venue { VenueID = 1, OwnerID = 2, Name = "City Sports Arena", Address = "123 Main St", City = "Metropolis", Lat = 12.9716, Long = 77.5946, ContactNumber = "1234567890", Description = "Multi-sport venue", CreatedAt = DateTime.UtcNow },
                new Venue { VenueID = 2, OwnerID = 2, Name = "Downtown Gym", Address = "456 Elm St", City = "Metropolis", Lat = 12.9720, Long = 77.5950, ContactNumber = "1234567891", Description = "Modern gym facility", CreatedAt = DateTime.UtcNow }
                // ...add more venues up to 10
            );
            // You can seed more entities similarly (VenueActivities, Slots, etc.)
        }
    }
}
