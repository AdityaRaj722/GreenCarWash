using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Repositories.Interfaces
{
    public interface ICarRepository
    {
        Task<Car> Add(Car car);
        Task<List<Car>> GetByUser(string userId);
        Task<Car> Update(Car car);
        Task<bool> Delete(int id);
    }
}