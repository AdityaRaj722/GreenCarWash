using System.ComponentModel.DataAnnotations;
namespace GreenCarWash.Models.Entities
{
    public class ServicePlan
    {
        public int Id { get; set; }
 
 
        [Required(ErrorMessage = "Service plan name is required")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name{ get; set; }
 
 
        [Required(ErrorMessage = "Price is required")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$",
            ErrorMessage = "Price must be a valid amount (e.g. 199 or 199.99)")]
        public string Price { get; set; }
 
        public bool IsActive { get; set; } = true;
    }
}