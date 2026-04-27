using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.DTOs.Auth
{
    public class RegisterDTO
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        [RegularExpression("^(Customer|Washer)$", ErrorMessage = "Role must be Customer or Washer.")]
        public string Role { get; set; }
    }
}
