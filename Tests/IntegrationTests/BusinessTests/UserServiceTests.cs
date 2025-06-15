using Microsoft.Extensions.Logging.Abstractions;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using System;
using System.Threading.Tasks;
using Xunit;

namespace StockExchange.Tests.IntegrationTests.BusinessTests
{
    public class UserServiceTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly UserService _userService;
        private readonly TestDatabaseFixture _fixture;

        public UserServiceTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;

            _userService = new UserService(
                _fixture.GetUserRepository(),
                NullLogger<UserService>.Instance
            );
        }

        [Fact]
        public async Task RegisterUserAsync_WithNewUser_ReturnsTrue()
        {
            // Arrange
            var username = $"testuser_{Guid.NewGuid()}";
            var email = $"{username}@example.com";
            var password = "Password123!";

            // Act
            var result = await _userService.RegisterUserAsync(username, email, password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task RegisterUserAsync_WithExistingUsername_ReturnsFalse()
        {
            // Arrange
            var username = $"existinguser_{Guid.NewGuid()}";
            var email = $"{username}@example.com";
            var password = "Password123!";

            var firstRegistration = await _userService.RegisterUserAsync(username, email, password);
            Assert.True(firstRegistration);

            // Act
            var secondRegistration = await _userService.RegisterUserAsync(username, email, password);

            // Assert
            Assert.False(secondRegistration);
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ReturnsUser()
        {
            // Arrange
            var username = $"abcdefg";
            var email = $"abcdegh@gmail.com";
            var password = "Password123!";

            await _userService.RegisterUserAsync(username, email, password);

            // Act
            var user = await _userService.LoginAsync(username, password);

            // Assert
            Assert.NotNull(user);
            Assert.Equal(username, user.Username);
            Assert.Equal(email, user.Email);
        }

        [Fact]
        public async Task LoginAsync_WithInvalidPassword_ReturnsNull()
        {
            // Arrange
            var username = $"invalidpassuser_{Guid.NewGuid()}";
            var email = $"{username}@example.com";
            var password = "Password123!";

            await _userService.RegisterUserAsync(username, email, password);

            // Act
            var user = await _userService.LoginAsync(username, "WrongPassword!");

            // Assert
            Assert.Null(user);
        }

        [Fact]
        public async Task GetAllUsersAsync_ReturnsListOfUsers()
        {
            // Arrange & Act
            var users = await _userService.GetAllUsersAsync();

            // Assert
            Assert.NotNull(users);
            Assert.NotEmpty(users);
            Assert.All(users, u => Assert.False(string.IsNullOrWhiteSpace(u.Username)));
        }
    }
}
