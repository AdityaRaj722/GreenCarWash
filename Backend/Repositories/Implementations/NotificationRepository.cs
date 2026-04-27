using GreenCarWash.Infrastructure.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
 
namespace GreenCarWash.Repositories.Implementations
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _db;
 
        public NotificationRepository(AppDbContext db)
        {
            _db = db;
        }
 
        public async Task Add(Notification notification)
        {
            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();
        }
 
        public Task<List<Notification>> GetByUser(string userId)
        {
            return Task.FromResult(_db.Notifications.Where(x => x.UserId == userId).ToList());
        }
    }
}
 