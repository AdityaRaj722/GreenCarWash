using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _service;
 
        public NotificationController(INotificationService service)
        {
            _service = service;
        }
 
        [HttpPost]
        public async Task<IActionResult> Send(Notification notification)
        {
            await _service.Send(notification);
            return Ok();
        }
 
        [HttpGet]
        public async Task<IActionResult> Get(string userId)
        {
            return Ok(await _service.Get(userId));
        }
    }
}