using GreenCarWash.Models.DTOs;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<ApplicationUser>> GetUsers();
        Task<List<ApplicationUser>> GetCustomers();
        Task<List<ApplicationUser>> GetWashers();
        Task<bool> Update(string id,UpdateUserDTO dto);
        Task<bool> Delete(string userId);
    }
}