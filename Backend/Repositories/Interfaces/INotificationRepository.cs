using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task Add(Notification notification);
        Task<List<Notification>> GetByUser(string userId);
    }
}