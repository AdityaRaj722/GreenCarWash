using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using GreenCarWash.API.Controllers;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.DTOs.Auth;
using GreenCarWash.Common.Exceptions;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class AuthControllerTests
    {
        private Mock<IAuthService> _authServiceMock;
        private AuthController _controller;

        [SetUp]
        public void Setup()
        {
            _authServiceMock = new Mock<IAuthService>();
            _controller = new AuthController(_authServiceMock.Object);
        }

        [Test]
        public async Task Register_ValidDto_ReturnsOk()
        {
            var dto = new RegisterDTO { Name = "Test", Email = "test@test.com", Password = "Pass123!", Role = "Customer" };
            _authServiceMock.Setup(x => x.Register(dto)).ReturnsAsync(new { message = "Registered" });

            var result = await _controller.Register(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task Register_DuplicateEmail_ReturnsBadRequest()
        {
            var dto = new RegisterDTO { Name = "Test", Email = "dup@test.com", Password = "Pass123!", Role = "Customer" };
            _authServiceMock.Setup(x => x.Register(dto)).ThrowsAsync(new CustomException("Email already exists"));

            var result = await _controller.Register(dto);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Login_ValidCredentials_ReturnsOk()
        {
            var dto = new LoginDTO { Email = "test@test.com", Password = "Pass123!" };
            _authServiceMock.Setup(x => x.Login(dto)).ReturnsAsync(new { token = "jwt-token" });

            var result = await _controller.Login(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task Login_WrongPassword_ReturnsUnauthorized()
        {
            var dto = new LoginDTO { Email = "test@test.com", Password = "wrong" };
            _authServiceMock.Setup(x => x.Login(dto)).ThrowsAsync(new CustomException("Invalid Password"));

            var result = await _controller.Login(dto);

            Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
        }

        [Test]
        public async Task Login_UserNotFound_ReturnsUnauthorized()
        {
            var dto = new LoginDTO { Email = "ghost@test.com", Password = "Pass123!" };
            _authServiceMock.Setup(x => x.Login(dto)).ThrowsAsync(new CustomException("User not found"));

            var result = await _controller.Login(dto);

            var unauthorized = result as UnauthorizedObjectResult;
            Assert.That(unauthorized, Is.Not.Null);
            Assert.That(unauthorized!.Value?.ToString(), Does.Contain("User not found"));
        }
    }
}
