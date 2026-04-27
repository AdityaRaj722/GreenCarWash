using GreenCarWash.Infrastructure.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
 
namespace GreenCarWash.Repositories.Implementations
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _db;
 
        public ReviewRepository(AppDbContext db)
        {
            _db = db;
        }
 
        public async Task Add(Review review)
        {
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();
        }
 
        public Task<List<Review>> GetByWasher(string washerId)
        {
            return Task.FromResult(_db.Reviews.Where(x => x.WasherId == washerId).ToList());
        }
    }
}