using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Services.Interfaces
{
    public interface INotificationService
    {
        Task Send(Notification notification);
        Task<List<Notification>> Get(string userId);
    }
}