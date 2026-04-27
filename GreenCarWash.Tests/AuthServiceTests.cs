using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using GreenCarWash.Services.Implementations;
using GreenCarWash.Models.Entities;
using GreenCarWash.DTOs.Auth;
using GreenCarWash.Common.Email;
using GreenCarWash.Common.Exceptions;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<UserManager<ApplicationUser>> _userManagerMock;
        private AuthService _authService;

        [SetUp]
        public void Setup()
        {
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
            _authService = new AuthService(_userManagerMock.Object, emailService);
        }

        [Test]
        public async Task Register_ValidData_ShouldCreateUser()
        {
            var registerDto = new RegisterDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!",
                Role = "Customer"
            };

            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerDto.Password))
                .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Customer"))
                .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.GenerateEmailConfirmationTokenAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync("token");

            var result = await _authService.Register(registerDto);

            Assert.That(result, Is.Not.Null);
            _userManagerMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerDto.Password), Times.Once);
        }

        [Test]
        public void Register_InvalidData_ShouldThrowException()
        {
            var registerDto = new RegisterDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!",
                Role = "Customer"
            };

            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerDto.Password))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Email already exists" }));

            var ex = Assert.ThrowsAsync<CustomException>(() => _authService.Register(registerDto));
            Assert.That(ex.Message, Does.Contain("Email already exists"));
        }

        [Test]
        public void Register2_InvalidData_ShouldThrowException()
        {
            var registerDto = new RegisterDTO
            {
                Name = "Test Washer",
                Email = "back@example.com",
                Password = "Password123!",
                Role = "Washer"
            };

            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerDto.Password))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Email already exists" }));

            var ex = Assert.ThrowsAsync<CustomException>(() => _authService.Register(registerDto));
            Assert.That(ex.Message, Does.Contain("Email already exists"));
        }

        [Test]
        public async Task Login_ValidCredentials_ShouldReturnToken()
        {
            var loginDto = new LoginDTO
            {
                Email = "test@example.com",
                Password = "Password123!"
            };

            var user = new ApplicationUser
            {
                Id = "user-id",
                UserName = loginDto.Email,
                Email = loginDto.Email,
                Name = "Test User",
                RoleType = "Customer"
            };

            _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(true);
            _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Customer" });

            var result = await _authService.Login(loginDto);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void Login_InvalidCredentials_ShouldThrowException()
        {
            var loginDto = new LoginDTO
            {
                Email = "test@example.com",
                Password = "wrongpassword"
            };

            var user = new ApplicationUser { Email = loginDto.Email, RoleType = "Customer" };

            _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(false);

            var ex = Assert.ThrowsAsync<CustomException>(() => _authService.Login(loginDto));
            Assert.That(ex.Message, Does.Contain("Invalid Password"));
        }

        [Test]
        public void Login_UserNotFound_ShouldThrowException()
        {
            var loginDto = new LoginDTO
            {
                Email = "nonexistent@example.com",
                Password = "Password123!"
            };

            _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync((ApplicationUser)null);

            var ex = Assert.ThrowsAsync<CustomException>(() => _authService.Login(loginDto));
            Assert.That(ex.Message, Does.Contain("User not found"));
        }
    }
}
