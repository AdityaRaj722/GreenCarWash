using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    [Authorize]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _service;
 
        public ReviewController(IReviewService service)
        {
            _service = service;
        }
 
        [HttpPost]
        public async Task<IActionResult> Add(Review review)
        {
            await _service.Add(review);
            return Ok();
        }
 
        [HttpGet]
        public async Task<IActionResult> Get(string washerId)
        {
            return Ok(await _service.Get(washerId));
        }
    }
}
 