using System.ComponentModel.DataAnnotations;
namespace GreenCarWash.Models.Entities
{
    public class Notification
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        public string UserId { get; set; }
 
        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; }
 
        public bool IsRead { get; set; } = false;
 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}