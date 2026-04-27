using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.DTOs.Order
{
    public class OrderCreateDTO
    {
        [Required]
        //[Range(1, int.MaxValue, ErrorMessage = "CarId must be a positive number.")]
        public int CarId { get; set; }

        [Required]
        //[Range(1, int.MaxValue, ErrorMessage = "ServicePlanId must be a positive number.")]
        public int ServicePlanId { get; set; }

        [Required]
        public DateTime ScheduleDate { get; set; }
    }
}
