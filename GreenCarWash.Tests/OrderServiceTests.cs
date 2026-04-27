using NUnit.Framework;
using Moq;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using GreenCarWash.Services.Implementations;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.DTOs.Order;
using GreenCarWash.Common.Constants;
using GreenCarWash.Common.Email;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class OrderServiceTests
    {
        private Mock<IOrderRepository> _orderRepoMock;
        private Mock<IUserRepository> _userRepoMock;
        private Mock<INotificationService> _notificationServiceMock;
        private Mock<UserManager<ApplicationUser>> _userManagerMock;
        private OrderService _orderService;

        [SetUp]
        public void Setup()
        {
            _orderRepoMock = new Mock<IOrderRepository>();
            _userRepoMock = new Mock<IUserRepository>();
            _notificationServiceMock = new Mock<INotificationService>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                Mock.Of<IUserStore<ApplicationUser>>(), null, null, null, null, null, null, null, null);

            var emailSettings = Options.Create(new EmailSettings
            {
                SmtpHost = "smtp.test.com",
                Port = 587,
                User = "test@test.com",
                Password = "password",
                From = "test@test.com",
                EnableSsl = false
            });
            var emailService = new EmailService(emailSettings);

            _orderService = new OrderService(
                _orderRepoMock.Object,
                _userRepoMock.Object,
                _notificationServiceMock.Object,
                emailService,
                _userManagerMock.Object);
        }

        [Test]
        public async Task Create_Order_ShouldReturnCreatedOrder()
        {
            var userId = "test-user-id";
            var dto = new OrderCreateDTO
            {
                CarId = 1,
                ServicePlanId = 1,
                ScheduleDate = DateTime.Now.AddDays(1)
            };

            var expectedOrder = new Order
            {
                Id = 1,
                CustomerId = userId,
                CarId = dto.CarId,
                ServicePlanId = dto.ServicePlanId,
                ScheduleDate = dto.ScheduleDate,
                Status = OrderStatus.Pending,
                Car = new Car { Model = "Test Car", Number = "ABC123" },
                ServicePlan = new ServicePlan { Name = "Basic", Price = "100" }
            };

            _orderRepoMock.Setup(x => x.Add(It.IsAny<Order>())).ReturnsAsync(expectedOrder);
            _userRepoMock.Setup(x => x.GetById(userId)).ReturnsAsync(new ApplicationUser { Id = userId, Name = "Test User", Email = "test@test.com" });
            _userRepoMock.Setup(x => x.GetByRole(Roles.Washer)).ReturnsAsync(new List<ApplicationUser>());
            _notificationServiceMock.Setup(x => x.Send(It.IsAny<Notification>())).Returns(Task.CompletedTask);

            var result = await _orderService.Create(userId, dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.CustomerId, Is.EqualTo(userId));
            Assert.That(result.Status, Is.EqualTo(OrderStatus.Pending));
            _orderRepoMock.Verify(x => x.Add(It.IsAny<Order>()), Times.Once);
        }

        [Test]
        public async Task DeclineOrder_NoWasherAvailable_ShouldReturnOrderUnchanged()
        {
            var orderId = 1;
            var washerId = "washer-id";
            var order = new Order { Id = orderId, Status = OrderStatus.Pending };

            _orderRepoMock.Setup(x => x.GetById(orderId)).ReturnsAsync(order);
            _userRepoMock.Setup(x => x.GetById(washerId)).ReturnsAsync(new ApplicationUser { Id = washerId, Name = "Test Washer" });

            var result = await _orderService.DeclineOrder(orderId, washerId);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo(OrderStatus.Pending));
        }

        [Test]
        public async Task AcceptOrder_WasherAvailable_ShouldAcceptOrder()
        {
            var orderId = 1;
            var washerId = "washer-id";
            var order = new Order
            {
                Id = orderId,
                Status = OrderStatus.Pending,
                ScheduleDate = DateTime.Now.AddDays(1),
                CustomerId = "cust-id",
                Car = new Car { Model = "Test Car", Number = "ABC123" },
                ServicePlan = new ServicePlan { Name = "Basic", Price = "100" }
            };
            var washer = new ApplicationUser { Id = washerId, Name = "Test Washer", Email = "washer@test.com" };
            var customer = new ApplicationUser { Id = "cust-id", Name = "Test Customer", Email = "customer@test.com" };

            _orderRepoMock.Setup(x => x.GetById(orderId)).ReturnsAsync(order);
            _userRepoMock.Setup(x => x.GetById(washerId)).ReturnsAsync(washer);
            _userRepoMock.Setup(x => x.GetById("cust-id")).ReturnsAsync(customer);
            _notificationServiceMock.Setup(x => x.Send(It.IsAny<Notification>())).Returns(Task.CompletedTask);

            var result = await _orderService.AcceptOrder(orderId, washerId);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.WasherId, Is.EqualTo(washerId));
            Assert.That(result.Status, Is.EqualTo(OrderStatus.Accepted));
            _orderRepoMock.Verify(x => x.Update(order), Times.Once);
        }
    }
}