using GreenCarWash.DTOs.Auth;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Object> Register(RegisterDTO dto);
 
        Task<Object> Login(LoginDTO dto);
    }
}