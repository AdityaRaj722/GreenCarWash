using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.DTOs;

namespace GreenCarWash.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
 
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
 
        public Task<List<ApplicationUser>> GetUsers()
        {
            return _repo.GetAll();
        }
 
        public Task<List<ApplicationUser>> GetCustomers()
        {
            return _repo.GetByRole("Customer");
        }
 
        public Task<List<ApplicationUser>> GetWashers()
        {
            return _repo.GetByRole("Washer");
        }
 
        public Task<bool> Update(string Userid,UpdateUserDTO dto)
        {
            return _repo.Update(Userid,dto);
        }
 
        public Task<bool> Delete(string userId)
        {
            return _repo.Delete(userId);
        }
    }
}