using GreenCarWash.Infrastructure.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
 
namespace GreenCarWash.Repositories.Implementations
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;
 
        public OrderRepository(AppDbContext db)
        {
            _db = db;
        }
 
        public async Task<Order> Add(Order order)
        {
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return await _db.Orders
                .Include(o => o.Car)
                .Include(o => o.ServicePlan)
                .FirstAsync(o => o.Id == order.Id);
        }
 
        public Task<List<Order>> GetAll()
        {
            return Task.FromResult(_db.Orders
                .Include(o => o.Car)
                .Include(o => o.ServicePlan)
                .ToList());
        }
 
        public Task<Order?> GetById(int id)
        {
            return Task.FromResult(_db.Orders
                .Include(o => o.Car)
                .Include(o => o.ServicePlan)
                .FirstOrDefault(x => x.Id == id));
        }
 
        public Task<List<Order>> GetByCustomer(string customerId)
        {
            return Task.FromResult(_db.Orders
                .Include(o => o.Car)
                .Include(o => o.ServicePlan)
                .Where(x => x.CustomerId == customerId).ToList());
        }
 
        public Task<List<Order>> GetByWasher(string washerId)
        {
            return Task.FromResult(_db.Orders
                .Include(o => o.Car)
                .Include(o => o.ServicePlan)
                .Where(x => x.WasherId == washerId).ToList());
        }
 
        public async Task Update(Order order)
        {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();
        }
 
        public async Task<bool> Delete(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return false;
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
 