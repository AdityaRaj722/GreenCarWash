using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.DTOs;

namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
 
        public UserController(IUserService service)
        {
            _service = service;
        }
 
        // [HttpGet]
        // public async Task<IActionResult> GetUsers()
        // {
        //     return Ok(await _service.GetUsers());
        // }
 
        [HttpGet("customers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetCustomers()
        {
            return Ok(await _service.GetCustomers());
        }
 
        [HttpGet("washers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetWashers()
        {
            return Ok(await _service.GetWashers());
        }
 
        [HttpPut("{userId}")]
        public async Task<IActionResult> Update(
            string userId,
            [FromBody] UpdateUserDTO dto)
        {
            var result = await _service.Update(userId, dto);
            if (!result)
                return NotFound();

            return  Ok("User updated");
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> Delete(string userId)
        {
            var result = await _service.Delete(userId);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
