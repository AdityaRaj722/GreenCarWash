using GreenCarWash.Infrastructure.Data;
using GreenCarWash.Models.DTOs;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
 
namespace GreenCarWash.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
 
        public UserRepository(AppDbContext db)
        {
            _db = db;
        }
 
        public Task<List<ApplicationUser>> GetAll()
        {
            return Task.FromResult(_db.Users.ToList());
        }
 
        public Task<List<ApplicationUser>> GetByRole(string role)
        {
            return Task.FromResult(_db.Users.Where(x => x.RoleType == role).ToList());
        }
 
        public Task<ApplicationUser?> GetById(string id)
        {
            return Task.FromResult(_db.Users.FirstOrDefault(x => x.Id == id));
        }
        public async Task<bool> Update(string id,UpdateUserDTO dto)
        {
            var user = await GetById(id);
            if (user == null)
            {
                return false;
            }
            user.Name = dto.Name ?? user.Name;

            if (dto.Email != null && dto.Email != user.Email)
            {
                user.Email = dto.Email;
                user.UserName = dto.Email;
                user.NormalizedEmail = dto.Email.ToUpper();
                user.NormalizedUserName = dto.Email.ToUpper();
                user.SecurityStamp = Guid.NewGuid().ToString();
            }

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(string id)
        {
            var user =await GetById(id);
            if (user == null)
            {
                return false;
            }
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
 