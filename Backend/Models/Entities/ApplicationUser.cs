using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; }
 
        
        [Required(ErrorMessage = "Role type is required")]
        [RegularExpression("Customer|Washer", 
            ErrorMessage = "RoleType must be Customer or Washer")]
        public string RoleType { get; set; }
 
        public bool IsActive { get; set; } = true;
    }
}