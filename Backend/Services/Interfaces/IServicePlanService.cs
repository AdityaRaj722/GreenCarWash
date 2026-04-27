using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface IServicePlanService
    {
        Task<List<ServicePlan>> Get();
        Task<ServicePlan> GetById(int id);
        Task<ServicePlan> Create(ServicePlan servicePlan);
        Task<ServicePlan> Update(ServicePlan servicePlan);
        Task<bool> Delete(int id);
    }
}