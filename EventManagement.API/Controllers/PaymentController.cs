using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EventManagement.API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentController : ControllerBase {
        private readonly PaymentService _paymentService;
        public PaymentController(PaymentService paymentService) { _paymentService = paymentService; }

        [HttpPost("initiate")]
        public async Task<IActionResult> InitiatePayment([FromBody] InitiatePaymentRequest req) {
            var payment = await _paymentService.InitiatePayment(req.BookingID, req.Amount, req.PaymentMode);
            return Ok(payment);
        }
        // Callback, refund endpoints
    }
    public class InitiatePaymentRequest {
        public int BookingID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; }
    }
}
