using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface IReviewService
    {
        Task Add(Review review);
        Task<List<Review>> Get(string washerId);
    }
}