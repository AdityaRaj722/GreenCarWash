using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface ICarService
    {
        Task<Car> Add(Car car);
        Task<List<Car>> Get(string userId);
        Task<Car> Update(Car car);
        Task<bool> Delete(int id);
    }
}