namespace GreenCarWash.DTOs.ServicePlan
{
    public class ServicePlanDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
