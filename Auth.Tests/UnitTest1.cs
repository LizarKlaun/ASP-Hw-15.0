using Auth.Controllers;
using Auth.Data;
using Auth.DTO;
using Auth.Model;
using Auth.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Auth.Tests
{
    public class AuthControllerTests
    {
        private readonly Mock<UserManager<AppUser>> _mockUserManager;
        private readonly Mock<SignInManager<AppUser>> _mockSignInManager;
        private readonly Mock<ITokenService> _mockTokenService;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            var userStore = new Mock<IUserStore<AppUser>>();
            _mockUserManager = new Mock<UserManager<AppUser>>(userStore.Object, null, null, null, null, null, null, null, null);
            _mockSignInManager = new Mock<SignInManager<AppUser>>(_mockUserManager.Object, null, null, null, null, null, null);
            _mockTokenService = new Mock<ITokenService>();
            _controller = new AuthController(_mockUserManager.Object, _mockSignInManager.Object, _mockTokenService.Object);
        }

        [Fact]
        public async Task Register_ReturnsOk_WhenUserCreated()
        {
            var registerDto = new RegisterRequest { Email = "test@test.com", Password = "Password123!" };

            _mockUserManager.Setup(u => u.CreateAsync(It.IsAny<AppUser>(), registerDto.Password))
                            .ReturnsAsync(IdentityResult.Success);
            _mockUserManager.Setup(u => u.AddToRoleAsync(It.IsAny<AppUser>(), "User"))
                            .ReturnsAsync(IdentityResult.Success);
            _mockTokenService.Setup(t => t.CreateAccessTokenAsync(It.IsAny<AppUser>()))
                             .ReturnsAsync(new AccessTokenResult { Token = "access", ExpiresAtUtc = DateTime.UtcNow.AddMinutes(30) });
            _mockTokenService.Setup(t => t.CreateRefreshTokenAsync(It.IsAny<AppUser>()))
                             .ReturnsAsync(new RefreshTokenResult { Token = "refresh", ExpireAtUtc = DateTime.UtcNow.AddDays(7) });

            var result = await _controller.Register(registerDto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}