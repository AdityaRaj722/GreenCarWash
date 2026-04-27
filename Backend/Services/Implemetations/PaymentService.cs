using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
 
namespace GreenCarWash.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;
 
        public PaymentService(IPaymentRepository repo)
        {
            _repo = repo;
        }
 
        public Task Pay(Payment payment)
        {
            payment.Status = "Paid";
            payment.PaymentDate = DateTime.Now;
            return _repo.Add(payment);
        }
 
        public Task<List<Payment>> GetAll()
        {
            return _repo.GetAll();
        }
 
        public Task<Payment> Update(Payment payment)
        {
            return _repo.Update(payment);
        }
    }
}