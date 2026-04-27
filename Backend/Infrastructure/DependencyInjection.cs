using GreenCarWash.Services.Interfaces;
using GreenCarWash.Services.Implementations;
using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Repositories.Implementations;
using GreenCarWash.Common.Email;
 
namespace GreenCarWash.Infrastructure.Configuration
{
    public static class DependencyInjection
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICarService, CarService>();
            services.AddScoped<IServicePlanService, ServicePlanService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IReportService, ReportService>();
 
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICarRepository, CarRepository>();
            services.AddScoped<IServicePlanRepository, ServicePlanRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
 
            services.AddScoped<EmailService>();
        }
    }
}
 