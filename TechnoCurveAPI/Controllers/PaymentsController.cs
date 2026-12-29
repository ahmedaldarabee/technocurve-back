using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers {
    
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase{

        private readonly IPayment _payment;

        public PaymentsController(IPayment payment){
            _payment = payment;
        }

        [HttpPost("create-payment")]
        public async Task<IActionResult> CreatePayment(string basketId, int deliveryMethodId){
            if (string.IsNullOrWhiteSpace(basketId))
                return BadRequest("Oops, please sender corrected data!");

            if (deliveryMethodId < 0)
                return BadRequest("Oops, please sender corrected data!");

            var basket = await this._payment.CreatePaymentAsync(basketId,deliveryMethodId);

            if(basket == null) 
                return NotFound("Oops, something went wrong about payment process.");
            

            return Ok(basket);
        }
    }
}
