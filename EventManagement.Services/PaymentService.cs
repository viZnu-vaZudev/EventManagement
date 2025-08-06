using EventManagement.Core.Entities;
using EventManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Services {
    public class PaymentService {
        private readonly AppDbContext _db;
        public PaymentService(AppDbContext db) { _db = db; }

        public async Task<Payment?> InitiatePayment(int bookingId, decimal amount, string mode) {
            var payment = new Payment {
                BookingID = bookingId,
                Amount = amount,
                PaymentMode = mode,
                Status = "Pending",
                PaidAt = DateTime.UtcNow
            };
            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();
            return payment;
        }
        // Payment gateway callback, refund, etc.
    }
}
