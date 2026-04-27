using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.DTOs.Auth;
using GreenCarWash.Common.Exceptions;

namespace GreenCarWash.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
 
        public AuthController(IAuthService service)
        {
            _service = service;
        }
 
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
           try 
            {
                var result = await _service.Register(dto);
                return Ok(result);
            }
            catch (CustomException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
 
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            try
            {
                var response = await _service.Login(dto);
                return Ok(response);
            }
            catch (CustomException ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }
        }
    }
}