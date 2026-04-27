using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using GreenCarWash.API.Controllers;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.DTOs.Order;
using GreenCarWash.Models.Entities;
using GreenCarWash.Common.Constants;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class OrderControllerTests
    {
        private Mock<IOrderService> _orderServiceMock;
        private OrderController _controller;

        [SetUp]
        public void Setup()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _controller = new OrderController(_orderServiceMock.Object);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "customer-id")
            }, "mock"));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Test]
        public async Task Create_ValidDto_ReturnsOk()
        {
            var dto = new OrderCreateDTO { CarId = 1, ServicePlanId = 1, ScheduleDate = DateTime.Now.AddDays(1) };
            var order = new Order
            {
                Id = 1, CustomerId = "customer-id", CarId = 1, ServicePlanId = 1,
                Status = OrderStatus.Pending,
                Car = new Car { Model = "X5", Number = "ABC" },
                ServicePlan = new ServicePlan { Name = "Basic", Price = "50" }
            };
            _orderServiceMock.Setup(x => x.Create("customer-id", dto)).ReturnsAsync(order);

            var result = await _controller.Create(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task Get_ReturnsAllOrders()
        {
            var orders = new List<Order>
            {
                new Order { Id = 1, Car = new Car { Model = "A", Number = "1" }, ServicePlan = new ServicePlan { Name = "B", Price = "10" } },
                new Order { Id = 2, Car = new Car { Model = "C", Number = "2" }, ServicePlan = new ServicePlan { Name = "D", Price = "20" } }
            };
            _orderServiceMock.Setup(x => x.GetAll()).ReturnsAsync(orders);

            var result = await _controller.Get();

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
        }

        [Test]
        public async Task GetByCustomer_ReturnsCustomerOrders()
        {
            var customerId = "customer-id";
            var orders = new List<Order>
            {
                new Order { Id = 1, CustomerId = customerId, Car = new Car { Model = "A", Number = "1" }, ServicePlan = new ServicePlan { Name = "B", Price = "10" } }
            };
            _orderServiceMock.Setup(x => x.GetByCustomer(customerId)).ReturnsAsync(orders);

            var result = await _controller.GetByCustomer(customerId);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetByWasher_ReturnsWasherOrders()
        {
            var washerId = "washer-id";
            var orders = new List<Order>
            {
                new Order { Id = 1, WasherId = washerId, Car = new Car { Model = "A", Number = "1" }, ServicePlan = new ServicePlan { Name = "B", Price = "10" } }
            };
            _orderServiceMock.Setup(x => x.GetByWasher(washerId)).ReturnsAsync(orders);

            var result = await _controller.GetByWasher(washerId);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task Delete_ExistingOrder_ReturnsNoContent()
        {
            _orderServiceMock.Setup(x => x.Delete(1)).ReturnsAsync(true);

            var result = await _controller.Delete(1);

            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }
    }
}
