using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Repositories.Interfaces
{
    public interface IServicePlanRepository
    {
        Task<List<ServicePlan>> GetAll();
        Task<ServicePlan> GetById(int id);
        Task<ServicePlan> Create(ServicePlan servicePlan);
        Task<ServicePlan> Update(ServicePlan servicePlan);
        Task<bool> Delete(int id);
    }
}