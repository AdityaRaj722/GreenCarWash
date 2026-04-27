using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.DTOs.Order;
using GreenCarWash.Common.Constants;
using GreenCarWash.Common.Email;
using Microsoft.AspNetCore.Identity;
 
namespace GreenCarWash.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly INotificationService _notificationService;
        private readonly EmailService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
 
        public OrderService(
            IOrderRepository repo,
            IUserRepository userRepo,
            INotificationService notificationService,
            EmailService emailService,
            UserManager<ApplicationUser> userManager)
        {
            _repo = repo;
            _userRepo = userRepo;
            _notificationService = notificationService;
            _emailService = emailService;
            _userManager = userManager;
        }
 
        public async Task<Order> Create(string userId, OrderCreateDTO dto)
        {
            var order = new Order
            {
                CustomerId = userId,
                CarId = dto.CarId,
                ServicePlanId = dto.ServicePlanId,
                ScheduleDate = dto.ScheduleDate,
                Status = OrderStatus.Pending
            };
 
            var createdOrder = await _repo.Add(order);

            var customer = await _userRepo.GetById(userId);
            if (customer != null && createdOrder.Car != null && createdOrder.ServicePlan != null)
            {
                // Confirm to customer
                var customerEmail = EmailContent.OrderAssignedToCustomer(
                    createdOrder.Id, customer.Name,
                    createdOrder.Car.Model, createdOrder.Car.Number,
                    createdOrder.ServicePlan.Name, createdOrder.ServicePlan.Price,
                    createdOrder.ScheduleDate);
                await NotifyUserAsync(customer, customerEmail, "Order Confirmation - Green Car Wash");

                // Notify all available washers
                var washers = await _userRepo.GetByRole(Roles.Washer);
                foreach (var washer in washers)
                {
                    var washerEmail = EmailContent.NewOrderNotifyWasher(
                        createdOrder.Id, washer.Name, customer.Name,
                        createdOrder.Car.Model, createdOrder.Car.Number,
                        createdOrder.ServicePlan.Name, createdOrder.ServicePlan.Price,
                        createdOrder.ScheduleDate.ToString("dddd, dd MMM yyyy hh:mm tt"));
                    await NotifyUserAsync(washer, washerEmail, "New Order Available - Green Car Wash");
                }
            }

            return createdOrder;
        }

        public Task<Order?> GetById(int orderId)
        {
            return _repo.GetById(orderId);
        }

        public async Task<Order?> AcceptOrder(int orderId, string washerId)
        {
            var order = await _repo.GetById(orderId);
            if (order == null || order.Status != OrderStatus.Pending) return null;

            var washer = await _userRepo.GetById(washerId);
            if (washer == null) return null;

            order.WasherId = washerId;
            order.Status = OrderStatus.Accepted;
            await _repo.Update(order);

            // Notify washer
            var washerEmail = EmailContent.OrderAcceptedToWasher(
                order.Id, washer.Name, order.Customer?.Name ?? "Customer",
                order.Car?.Model ?? "N/A", order.Car?.Number ?? "N/A",
                order.ServicePlan?.Name ?? "N/A",
                order.ScheduleDate.ToString("dddd, dd MMM yyyy hh:mm tt"));
            await NotifyUserAsync(washer, washerEmail, "Order Accepted - Green Car Wash");

            // Notify customer
            var customer = await _userRepo.GetById(order.CustomerId);
            if (customer != null)
            {
                var customerEmail = EmailContent.OrderAcceptedToCustomer(
                    order.Id, customer.Name, washer.Name,
                    order.Car?.Model ?? "N/A", order.Car?.Number ?? "N/A",
                    order.ServicePlan?.Name ?? "N/A", order.ServicePlan?.Price ?? "N/A",
                    order.ScheduleDate.ToString("dddd, dd MMM yyyy hh:mm tt"));
                await NotifyUserAsync(customer, customerEmail, "Your Order Has Been Accepted - Green Car Wash");
            }

            return order;
        }

        public async Task<Order?> DeclineOrder(int orderId, string washerId)
        {
            var order = await _repo.GetById(orderId);
            if (order == null || order.Status != OrderStatus.Pending) return null;

            // Keep status Pending so other washers or admin can still act on it
            // Just notify admin that a washer declined
            var washer = await _userRepo.GetById(washerId);
            Console.WriteLine($"Washer {washer?.Name} declined order #{orderId}");

            return order;
        }

        public async Task<Order?> AdminAssignWasher(int orderId, string washerId)
        {
            var order = await _repo.GetById(orderId);
            if (order == null) return null;

            var washer = await _userRepo.GetById(washerId);
            if (washer == null) return null;

            order.WasherId = washerId;
            order.Status = OrderStatus.Assigned;
            await _repo.Update(order);

            var scheduleStr = order.ScheduleDate.ToString("dddd, dd MMM yyyy hh:mm tt");

            // Notify washer
            var washerEmail = EmailContent.AdminAssignedToWasher(
                order.Id, washer.Name, order.Customer?.Name ?? "Customer",
                order.Car?.Model ?? "N/A", order.Car?.Number ?? "N/A",
                order.ServicePlan?.Name ?? "N/A", scheduleStr);
            await NotifyUserAsync(washer, washerEmail, "New Order Assigned by Admin - Green Car Wash");

            // Notify customer
            var customer = await _userRepo.GetById(order.CustomerId);
            if (customer != null)
            {
                var customerEmail = EmailContent.AdminAssignedToCustomer(
                    order.Id, customer.Name, washer.Name, scheduleStr);
                await NotifyUserAsync(customer, customerEmail, "Washer Assigned to Your Order - Green Car Wash");
            }

            return order;
        }
 
        public Task<List<Order>> GetAll()
        {
            return _repo.GetAll();
        }
 
        public Task<List<Order>> GetByCustomer(string customerId)
        {
            return _repo.GetByCustomer(customerId);
        }
 
        public Task<List<Order>> GetByWasher(string washerId)
        {
            return _repo.GetByWasher(washerId);
        }
 
        public async Task<Order?> UpdateStatus(int orderId, string status, string userId)
        {
            var order = await _repo.GetById(orderId);
            if (order == null) return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);
            bool isAdmin = roles.Contains(Roles.Admin);
            bool isWasher = roles.Contains(Roles.Washer);
            bool isCustomer = roles.Contains(Roles.Customer);

            if (isAdmin)
            {
                // Admin can update to any status
            }
            else if (isWasher && order.WasherId == userId)
            {
               
                if (order.Status != OrderStatus.Accepted && order.Status != OrderStatus.Assigned) return null;
                if (status != OrderStatus.Completed) return null;
            }
            else if (isCustomer && order.CustomerId == userId)
            {
                
                if (order.Status != OrderStatus.Pending || status != OrderStatus.Cancelled) return null;
            }
            else
            {
                return null;
            }

            order.Status = status;
            await _repo.Update(order);

            if (status == OrderStatus.Completed || status == OrderStatus.Cancelled)
            {
                var customer = await _userRepo.GetById(order.CustomerId);
                if (customer != null)
                {
                    var htmlEmail = EmailContent.OrderStatusChanged(order.Id, status);
                    await NotifyUserAsync(customer, htmlEmail, $"Order {status} - Green Car Wash");
                }
            }

            return order;
        }
 
        public Task<bool> Delete(int orderId)
        {
            return _repo.Delete(orderId);
        }
 
        private async Task NotifyUserAsync(ApplicationUser user, string htmlMessage, string subject)
        {
            if (user == null || string.IsNullOrEmpty(user.Email))
                return;
 
            var notification = new Notification
            {
                UserId = user.Id,
                Message = subject
            };
 
            await _notificationService.Send(notification);
 
            try
            {
               
                await _emailService.Send(user.Email, subject, htmlMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SMTP Error (10060 or other): {ex.Message}");
            }
        }
    }
}