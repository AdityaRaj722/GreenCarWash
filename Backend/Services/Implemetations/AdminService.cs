using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepo;
        private readonly IOrderRepository _orderRepo;
 
        public AdminService(IUserRepository userRepo, IOrderRepository orderRepo)
        {
            _userRepo = userRepo;
            _orderRepo = orderRepo;
        }
 
        public Task<List<ApplicationUser>> GetUsers()
        {
            return _userRepo.GetAll();
        }
 
        public Task<List<Order>> GetOrders()
        {
            return _orderRepo.GetAll();
        }
    }
}