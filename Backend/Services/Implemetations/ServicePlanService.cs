using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;
 
namespace GreenCarWash.Services.Implementations
{
    public class ServicePlanService : IServicePlanService
    {
        private readonly IServicePlanRepository _repo;
 
        public ServicePlanService(IServicePlanRepository repo)
        {
            _repo = repo;
        }
 
        public Task<List<ServicePlan>> Get() => _repo.GetAll();
 
        public Task<ServicePlan> GetById(int id) => _repo.GetById(id);
 
        public Task<ServicePlan> Create(ServicePlan servicePlan) => _repo.Create(servicePlan);
 
        public Task<ServicePlan> Update(ServicePlan servicePlan) => _repo.Update(servicePlan);
 
        public Task<bool> Delete(int id) => _repo.Delete(id);
    }
}