using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.DTOs;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/washers")]
    [Authorize(Roles = "Washer")]
    public class WasherController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IReviewService _reviewService;
        private readonly IUserService _userService;
 
        public WasherController(IOrderService orderService, IReviewService reviewService, IUserService userService)
        {
            _orderService = orderService;
            _reviewService = reviewService;
            _userService = userService;
        }
 
        [HttpGet("orders/pending")]
        public async Task<IActionResult> GetPendingOrders()
        {
            var orders = await _orderService.GetAll();
            var pending = orders.Where(o => o.Status == "Pending").ToList();
            return Ok(pending);
        }

        [HttpPut("orders/{orderId}/accept")]
        public async Task<IActionResult> AcceptOrder(int orderId)
        {
            var washerId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(washerId)) return Unauthorized();

            var order = await _orderService.AcceptOrder(orderId, washerId);
            if (order == null) return BadRequest("Order not found or already accepted.");
            return Ok(order);
        }

        [HttpPut("orders/{orderId}/decline")]
        public async Task<IActionResult> DeclineOrder(int orderId)
        {
            var washerId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(washerId)) return Unauthorized();

            var order = await _orderService.DeclineOrder(orderId, washerId);
            if (order == null) return BadRequest("Order not found or cannot be declined.");
            return Ok("Order declined.");
        }
 
        [HttpGet("reviews")]
        public async Task<IActionResult> GetReviews()
        {
            var userId = User.Identity?.Name;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Ok(await _reviewService.Get(userId));
        }
 
        [HttpPut("orders/{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] string status)
        {
            if (User.Identity == null || string.IsNullOrEmpty(User.Identity.Name)) return Unauthorized();
            var userId = User.Identity.Name;
 
            var order = await _orderService.UpdateStatus(orderId, status, userId);
            if (order == null) return Forbid();
            return Ok(order);
        }
 
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(UpdateUserDTO dto)
        {
            var userId = User.Identity?.Name;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var result = await _userService.Update(userId, dto);
            if (!result) return NotFound();
            return Ok();
        }
    }
}