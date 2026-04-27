using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using GreenCarWash.API.Controllers;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.DTOs;
using GreenCarWash.Common.Constants;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class WasherControllerTests
    {
        private Mock<IOrderService> _orderServiceMock;
        private Mock<IReviewService> _reviewServiceMock;
        private Mock<IUserService> _userServiceMock;
        private WasherController _controller;

        [SetUp]
        public void Setup()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _reviewServiceMock = new Mock<IReviewService>();
            _userServiceMock = new Mock<IUserService>();
            _controller = new WasherController(_orderServiceMock.Object, _reviewServiceMock.Object, _userServiceMock.Object);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "washer-id"),
                new Claim(ClaimTypes.Name, "washer-id")
            }, "mock"));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Test]
        public async Task GetPendingOrders_ReturnsPendingOnly()
        {
            var orders = new List<Order>
            {
                new Order { Id = 1, Status = OrderStatus.Pending },
                new Order { Id = 2, Status = OrderStatus.Accepted }
            };
            _orderServiceMock.Setup(x => x.GetAll()).ReturnsAsync(orders);

            var result = await _controller.GetPendingOrders();

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            var pending = ok!.Value as List<Order>;
            Assert.That(pending, Is.Not.Null);
            Assert.That(pending!.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task AcceptOrder_ValidOrder_ReturnsOk()
        {
            var order = new Order { Id = 1, WasherId = "washer-id", Status = OrderStatus.Accepted };
            _orderServiceMock.Setup(x => x.AcceptOrder(1, "washer-id")).ReturnsAsync(order);

            var result = await _controller.AcceptOrder(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task AcceptOrder_NotFound_ReturnsBadRequest()
        {
            _orderServiceMock.Setup(x => x.AcceptOrder(99, "washer-id")).ReturnsAsync((Order?)null);

            var result = await _controller.AcceptOrder(99);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task DeclineOrder_ValidOrder_ReturnsOk()
        {
            var order = new Order { Id = 1, Status = OrderStatus.Pending };
            _orderServiceMock.Setup(x => x.DeclineOrder(1, "washer-id")).ReturnsAsync(order);

            var result = await _controller.DeclineOrder(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetReviews_AuthenticatedWasher_ReturnsOk()
        {
            var reviews = new List<Review> { new Review { Id = 1, WasherId = "washer-id", Rating = 5 } };
            _reviewServiceMock.Setup(x => x.Get("washer-id")).ReturnsAsync(reviews);

            var result = await _controller.GetReviews();

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}
