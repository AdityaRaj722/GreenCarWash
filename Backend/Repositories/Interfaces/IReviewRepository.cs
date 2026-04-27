using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task Add(Review review);
        Task<List<Review>> GetByWasher(string washerId);
    }
}