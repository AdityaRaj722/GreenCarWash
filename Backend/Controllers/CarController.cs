using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.DTOs.Car;
 
namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/cars")]
    [Authorize]
    public class CarController : ControllerBase
    {
        private readonly ICarService _service;
 
        public CarController(ICarService service)
        {
            _service = service;
        }
 
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Add([FromBody] CarDTO carDto)
        {
            var customerId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(customerId))
                return Unauthorized("User ID not found in token.");

            var car = new Car
            {
                Model = carDto.Model,
                Number = carDto.Number,
                CustomerId = customerId
            };
            return Ok(await _service.Add(car));
        }
 
        [HttpGet]
        public async Task<IActionResult> Get(string userId)
        {
            return Ok(await _service.Get(userId));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] CarDTO carDto)
        {
            var car = new Car
            {
                Id = id,
                Model = carDto.Model,
                Number = carDto.Number
            };
            var updatedCar = await _service.Update(car);
            return Ok(updatedCar);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}