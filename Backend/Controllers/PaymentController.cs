using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;
 
        public PaymentController(IPaymentService service)
        {
            _service = service;
        }
 
        [HttpPost]
        public async Task<IActionResult> Pay(Payment payment)
        {
            await _service.Pay(payment);
            return Ok();
        }
 
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAll());
        }
 
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Payment payment)
        {
            payment.Id = id;
            var updatedPayment = await _service.Update(payment);
            return Ok(updatedPayment);
        }
    }
}