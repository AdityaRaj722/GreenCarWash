using GreenCarWash.Models.DTOs;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> GetAll();
        Task<List<ApplicationUser>> GetByRole(string role);
        Task<ApplicationUser?> GetById(string id);
        Task<bool> Update(string id,UpdateUserDTO dto);
        Task<bool> Delete(string id);
    }
}