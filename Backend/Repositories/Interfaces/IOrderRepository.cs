using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> Add(Order order);
        Task<List<Order>> GetAll();
        Task<Order?> GetById(int id);
        Task Update(Order order);
        Task<List<Order>> GetByCustomer(string customerId);
        Task<List<Order>> GetByWasher(string washerId);
        Task<bool> Delete(int id);
    }
}