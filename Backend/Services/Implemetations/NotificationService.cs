using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repo;
 
        public NotificationService(INotificationRepository repo)
        {
            _repo = repo;
        }
 
        public Task Send(Notification notification)
        {
            return _repo.Add(notification);
        }
 
        public Task<List<Notification>> Get(string userId)
        {
            return _repo.GetByUser(userId);
        }
    }
}