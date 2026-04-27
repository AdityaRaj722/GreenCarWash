using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface IAdminService
    {
        Task<List<ApplicationUser>> GetUsers();
        Task<List<Order>> GetOrders();
    }
}
 