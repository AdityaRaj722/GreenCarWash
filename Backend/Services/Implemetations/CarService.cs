using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Implementations
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _repo;
 
        public CarService(ICarRepository repo)
        {
            _repo = repo;
        }
 
        public Task<Car> Add(Car car) => _repo.Add(car);
 
        public Task<List<Car>> Get(string userId) => _repo.GetByUser(userId);
 
        public Task<Car> Update(Car car) => _repo.Update(car);

        public Task<bool> Delete(int id) => _repo.Delete(id);
    }
}