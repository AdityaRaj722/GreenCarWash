using GreenCarWash.Infrastructure.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
 
namespace GreenCarWash.Repositories.Implementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _db;
 
        public PaymentRepository(AppDbContext db)
        {
            _db = db;
        }
 
        public async Task Add(Payment payment)
        {
            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();
        }
 
        public Task<List<Payment>> GetAll()
        {
            return Task.FromResult(_db.Payments.ToList());
        }
 
        public async Task<Payment> Update(Payment payment)
        {
            _db.Payments.Update(payment);
            await _db.SaveChangesAsync();
            return payment;
        }
    }
}
 