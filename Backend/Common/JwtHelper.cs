using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Common.JWT
{
    public class JwtHelper
    {
        public static string GenerateToken(ApplicationUser user, string role, string key)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Id),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, role)
            };
 
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
 
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256)
            );
 
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
 