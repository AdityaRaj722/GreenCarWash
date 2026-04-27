using GreenCarWash.Infrastructure.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
 
namespace GreenCarWash.Repositories.Implementations
{
    public class ServicePlanRepository : IServicePlanRepository
    {
        private readonly AppDbContext _db;
 
        public ServicePlanRepository(AppDbContext db)
        {
            _db = db;
        }
 
        public Task<List<ServicePlan>> GetAll()
        {
            return Task.FromResult(_db.ServicePlans.ToList());
        }
 
        public async Task<ServicePlan> GetById(int id)
        {
            return await _db.ServicePlans.FindAsync(id);
        }
 
        public async Task<ServicePlan> Create(ServicePlan servicePlan)
        {
            _db.ServicePlans.Add(servicePlan);
            await _db.SaveChangesAsync();
            return servicePlan;
        }
 
        public async Task<ServicePlan> Update(ServicePlan servicePlan)
        {
            _db.ServicePlans.Update(servicePlan);
            await _db.SaveChangesAsync();
            return servicePlan;
        }
 
        public async Task<bool> Delete(int id)
        {
            var servicePlan = await _db.ServicePlans.FindAsync(id);
            if (servicePlan == null) return false;
            _db.ServicePlans.Remove(servicePlan);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}