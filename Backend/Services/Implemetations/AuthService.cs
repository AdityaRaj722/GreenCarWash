using Microsoft.AspNetCore.Identity;
using GreenCarWash.Models.Entities;
using GreenCarWash.DTOs.Auth;
using GreenCarWash.Common.JWT;
using GreenCarWash.Common.Email;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Common.Exceptions;
using GreenCarWash.Common.Constants;

namespace GreenCarWash.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailService _email;
        private readonly string _jwtKey;
 
        public AuthService(UserManager<ApplicationUser> um, EmailService email)
        {
            _userManager = um;
            _email = email;
            _jwtKey = "THIS_IS_A_VERY_LONG_SECRET_KEY_FOR_JWT_TOKEN_GENERATION_123456789";
        }
 
        public async Task<Object> Register(RegisterDTO dto)
        {
            if (dto.Role != Roles.Customer && dto.Role != Roles.Washer)
                throw new CustomException("Only Customer and Washer registration is allowed.");
 
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                Name = dto.Name,
                RoleType = dto.Role
            };
 
            var result = await _userManager.CreateAsync(user, dto.Password);
 
            if (!result.Succeeded)
                throw new CustomException("Registration Failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
 
            await _userManager.AddToRoleAsync(user, dto.Role);
 
            var jwtToken = JwtHelper.GenerateToken(user, dto.Role, _jwtKey);
 
            return new 
            { 
                Message = "User registered successfully",
                Token = jwtToken,
                Data = dto 
            };
        }
 
        public async Task<object> Login(LoginDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
 
            if (user == null)
                throw new CustomException("User not found");
 
            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                throw new CustomException("Invalid Password");
 
            var roles = await _userManager.GetRolesAsync(user);
            var token = JwtHelper.GenerateToken(user, roles[0], _jwtKey);
 
            return new 
            { 
                Token = token, 
                Data = dto 
            };
        }
    }
}