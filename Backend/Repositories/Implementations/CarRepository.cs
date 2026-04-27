using GreenCarWash.Infrastructure.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
 
namespace GreenCarWash.Repositories.Implementations
{
    public class CarRepository : ICarRepository
    {
        private readonly AppDbContext _db;
 
        public CarRepository(AppDbContext db)
        {
            _db = db;
        }
 
        public async Task<Car> Add(Car car)
        {
            _db.Cars.Add(car);
            await _db.SaveChangesAsync();
            return car;
        }
        public Task<List<Car>> GetByUser(string userId)
        {
            return Task.FromResult(_db.Cars.Where(x => x.CustomerId == userId).ToList());
        }
        public async Task<Car> Update(Car car)
        {
            _db.Cars.Update(car);
            await _db.SaveChangesAsync();
            return car;
        }
       

        public async Task<bool> Delete(int id)
        {
            var car = await _db.Cars.FindAsync(id);
            if (car == null) return false;
            _db.Cars.Remove(car);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
 