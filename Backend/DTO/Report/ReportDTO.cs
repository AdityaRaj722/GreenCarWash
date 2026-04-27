namespace GreenCarWash.DTOs.Report
{
    public class ReportDTO
    {
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
        public OrderSummaryDTO Orders { get; set; }
        public RevenueSummaryDTO Revenue { get; set; }
        public List<WasherReportDTO> Washers { get; set; }
        public List<CustomerReportDTO> Customers { get; set; }
    }

    public class OrderSummaryDTO
    {
        public int Total { get; set; }
        public int Pending { get; set; }
        public int Accepted { get; set; }
        public int Assigned { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
    }

    public class RevenueSummaryDTO
    {
        public decimal Total { get; set; }
        public List<PlanRevenueDTO> ByServicePlan { get; set; }
    }

    public class PlanRevenueDTO
    {
        public string PlanName { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class WasherReportDTO
    {
        public string WasherName { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
    }

    public class CustomerReportDTO
    {
        public string CustomerName { get; set; }
        public int TotalOrders { get; set; }
    }
}
