using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.DTOs.Order;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
 
        public OrderController(IOrderService service)
        {
            _service = service;
        }

        private static OrderResponseDTO ToDto(Order o) => new()
        {
            Id = o.Id,
            CustomerId = o.CustomerId,
            WasherId = o.WasherId,
            CarId = o.CarId,
            CarModel = o.Car?.Model,
            CarNumber = o.Car?.Number,
            ServicePlanId = o.ServicePlanId,
            ServicePlanName = o.ServicePlan?.Name,
            ServicePlanPrice = o.ServicePlan?.Price,
            Status = o.Status,
            ScheduleDate = o.ScheduleDate,
            CreatedAt = o.CreatedAt
        };
 
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(OrderCreateDTO dto)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token.");
            
            var order = await _service.Create(userId, dto);
            return Ok(ToDto(order));
        }
 
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var orders = await _service.GetAll();
            return Ok(orders.Select(ToDto));
        }
 
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomer(string customerId)
        {
            var orders = await _service.GetByCustomer(customerId);
            return Ok(orders.Select(ToDto));
        }
 
        [HttpGet("washer/{washerId}")]
        public async Task<IActionResult> GetByWasher(string washerId)
        {
            var orders = await _service.GetByWasher(washerId);
            return Ok(orders.Select(ToDto));
        }
 
        [HttpDelete("{orderId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int orderId)
        {
            var result = await _service.Delete(orderId);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}