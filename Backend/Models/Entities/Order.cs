
using System;
using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.Entities
{
    public class Order
    {
        public int Id { get; set; }
 
        [Required(ErrorMessage = "Customer ID is required")]
        public string CustomerId { get; set; }
        public ApplicationUser Customer { get; set; }
 
        public string? WasherId { get; set; }
        public ApplicationUser? Washer { get; set; }
 
        [Required(ErrorMessage = "Car is required")]        
        public int CarId { get; set; }
        public Car Car { get; set; }
 
        public int ServicePlanId { get; set; }
        public ServicePlan ServicePlan { get; set; }
 

        [Required(ErrorMessage = "Schedule date is required")]
        [DataType(DataType.DateTime)]
        public DateTime ScheduleDate { get; set; }
 
 
        [Required(ErrorMessage = "Order status is required")]
        [RegularExpression("Pending|Accepted|Completed|Cancelled",
            ErrorMessage = "Status must be Pending, Accepted, Completed or Cancelled")]
        public string Status { get; set; } 
 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}