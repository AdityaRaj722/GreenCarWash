using System.ComponentModel.DataAnnotations;
namespace GreenCarWash.Models.Entities
{
    public class Car
    {
        public int Id { get; set; }
 
        [Required(ErrorMessage = "Car model is required")]
        [StringLength(100, ErrorMessage = "Model name cannot exceed 100 characters")]
        public string Model { get; set; }
 
        [Required(ErrorMessage = "Car number is required")]
        [StringLength(15, MinimumLength = 5, 
            ErrorMessage = "Car number must be between 5 and 15 characters")]
        public string Number { get; set; }

        [Required(ErrorMessage = "Customer ID is required")]
        public string CustomerId { get; set; }
    }
}