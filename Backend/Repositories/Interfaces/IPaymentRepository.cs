using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task Add(Payment payment);
        Task<List<Payment>> GetAll();
        Task<Payment> Update(Payment payment);
    }
}