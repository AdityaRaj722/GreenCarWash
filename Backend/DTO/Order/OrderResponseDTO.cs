namespace GreenCarWash.DTOs.Order
{
    public class OrderResponseDTO
    {
        public int Id { get; set; }
        public string? CustomerId { get; set; }
        public string? WasherId { get; set; }
        public int CarId { get; set; }
        public string? CarModel { get; set; }
        public string? CarNumber { get; set; }
        public int ServicePlanId { get; set; }
        public string? ServicePlanName { get; set; }
        public string? ServicePlanPrice { get; set; }
        public string? Status { get; set; }
        public DateTime ScheduleDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}