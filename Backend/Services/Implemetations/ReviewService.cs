using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _repo;
 
        public ReviewService(IReviewRepository repo)
        {
            _repo = repo;
        }
 
        public Task Add(Review review) => _repo.Add(review);
 
        public Task<List<Review>> Get(string washerId)
            => _repo.GetByWasher(washerId);
    }
}