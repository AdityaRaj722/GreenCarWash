using GreenCarWash.DTOs.Report;
using GreenCarWash.Common.Constants;
using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;

namespace GreenCarWash.Services.Implementations
{
    public class ReportService : IReportService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IUserRepository _userRepo;

        public ReportService(IOrderRepository orderRepo, IUserRepository userRepo)
        {
            _orderRepo = orderRepo;
            _userRepo = userRepo;
        }

        public async Task<ReportDTO> GenerateReport()
        {
            var orders = await _orderRepo.GetAll();
            var customers = await _userRepo.GetByRole(Roles.Customer);
            var washers = await _userRepo.GetByRole(Roles.Washer);

            // Order summary
            var orderSummary = new OrderSummaryDTO
            {
                Total = orders.Count,
                Pending = orders.Count(o => o.Status == OrderStatus.Pending),
                Accepted = orders.Count(o => o.Status == OrderStatus.Accepted),
                Assigned = orders.Count(o => o.Status == OrderStatus.Assigned),
                Completed = orders.Count(o => o.Status == OrderStatus.Completed),
                Cancelled = orders.Count(o => o.Status == OrderStatus.Cancelled)
            };

            // Revenue summary — only completed orders
            var completedOrders = orders.Where(o => o.Status == OrderStatus.Completed).ToList();

            var byPlan = completedOrders
                .Where(o => o.ServicePlan != null)
                .GroupBy(o => o.ServicePlan.Name)
                .Select(g => new PlanRevenueDTO
                {
                    PlanName = g.Key,
                    TotalOrders = g.Count(),
                    TotalRevenue = g.Sum(o => decimal.TryParse(o.ServicePlan.Price, out var p) ? p : 0)
                }).ToList();

            var revenue = new RevenueSummaryDTO
            {
                Total = byPlan.Sum(p => p.TotalRevenue),
                ByServicePlan = byPlan
            };

            // Washer report
            var washerReport = washers.Select(w => new WasherReportDTO
            {
                WasherName = w.Name,
                TotalOrders = orders.Count(o => o.WasherId == w.Id),
                CompletedOrders = orders.Count(o => o.WasherId == w.Id && o.Status == OrderStatus.Completed)
            }).ToList();

            // Customer report
            var customerReport = customers.Select(c => new CustomerReportDTO
            {
                CustomerName = c.Name,
                TotalOrders = orders.Count(o => o.CustomerId == c.Id)
            }).ToList();

            return new ReportDTO
            {
                Orders = orderSummary,
                Revenue = revenue,
                Washers = washerReport,
                Customers = customerReport
            };
        }
    }
}
