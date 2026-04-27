using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
 
namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _service;
        private readonly IOrderService _orderService;
        private readonly IReportService _reportService;
        
 
        public AdminController(IAdminService service, IOrderService orderService, IReportService reportService)
        {
            _service = service;
            _orderService = orderService;
            _reportService=reportService;
        }
    
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _service.GetUsers());
        }
 
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            return Ok(await _service.GetOrders());
        }
 
        [HttpPost("orders/assign/{orderId}")]
        public async Task<IActionResult> AssignOrder(int orderId, [FromQuery] string washerId)
        {
            if (string.IsNullOrEmpty(washerId))
                return BadRequest("washerId is required.");

            var order = await _orderService.AdminAssignWasher(orderId, washerId);
            if (order == null) return NotFound("Order or washer not found.");
            return Ok(order);
        }
        [HttpGet("reports/")]
        public async Task<IActionResult> GetReports()
        {
            var reports = await _reportService.GenerateReport();
            return Ok(reports);
        }
    }
}
 