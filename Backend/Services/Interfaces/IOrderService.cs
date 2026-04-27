using GreenCarWash.DTOs.Order;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> Create(string userId, OrderCreateDTO dto);
        Task<List<Order>> GetAll();
        Task<Order?> GetById(int orderId);
        Task<List<Order>> GetByCustomer(string customerId);
        Task<List<Order>> GetByWasher(string washerId);
        Task<Order?> AcceptOrder(int orderId, string washerId);
        Task<Order?> DeclineOrder(int orderId, string washerId);
        Task<Order?> AdminAssignWasher(int orderId, string washerId);
        Task<Order?> UpdateStatus(int orderId, string status, string userId);
        Task<bool> Delete(int orderId);
    }
}