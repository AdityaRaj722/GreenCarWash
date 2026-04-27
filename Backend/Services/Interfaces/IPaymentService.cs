using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface IPaymentService
    {
        Task Pay(Payment payment);
        Task<List<Payment>> GetAll();
        Task<Payment> Update(Payment payment);
    }
}