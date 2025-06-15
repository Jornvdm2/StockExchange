using System.Threading.Tasks;
using Moq;
using Xunit;
using StockExchange.Business.Services;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Domain;
using BCrypt;
using Microsoft.Extensions.Logging.Abstractions;

namespace StockExchange.Tests.UnitTests.BusinessTests
{
    public class UserServiceTests
    {
        [Fact]
        public async Task RegisterUserAsync_UserAlreadyExists_ReturnsFalse()
        {
            // Arrange
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.ExistsAsync("existingUser")).ReturnsAsync(true);
            var service = new UserService(mockRepo.Object, NullLogger<UserService>.Instance);

            // Act
            var result = await service.RegisterUserAsync("existingUser", "email@gmail.com", "12345678");

            // Assert
            Assert.False(result);
            mockRepo.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task RegisterUserAsync_NewUser_AddsUserAndReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.ExistsAsync("newUser")).ReturnsAsync(false);

            User capturedUser = null;
            mockRepo.Setup(r => r.AddUserAsync(It.IsAny<User>()))
                    .Callback<User>(u => capturedUser = u)
                    .Returns(Task.CompletedTask);

            var service = new UserService(mockRepo.Object, NullLogger<UserService>.Instance);

            // Act
            var result = await service.RegisterUserAsync("newUser", "new@gmail.com", "12345678");

            // Assert
            Assert.True(result);
            Assert.NotNull(capturedUser);
            Assert.Equal("newUser", capturedUser.Username);
            Assert.Equal("new@gmail.com", capturedUser.Email);
            Assert.True(BCrypt.Net.BCrypt.Verify("12345678", capturedUser.Password));
        }

        [Fact]
        public async Task LoginAsync_UserNotFound_ReturnsNull()
        {
            // Arrange
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetUserByUsernameAsync("missingUser")).ReturnsAsync((User)null);
            var service = new UserService(mockRepo.Object, NullLogger<UserService>.Instance);

            // Act
            var result = await service.LoginAsync("missingUser", "12345678");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task LoginAsync_PasswordMatches_ReturnsNotNull()
        {
            // Arrange
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");
            var user = new User
            {
                Username = "user1",
                Password = hashedPassword
            };

            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetUserByUsernameAsync("user1")).ReturnsAsync(user);
            var service = new UserService(mockRepo.Object, NullLogger<UserService>.Instance);

            // Act
            var result = await service.LoginAsync("user1", "correctPassword");

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task LoginAsync_WrongPassword_ReturnsFalse()
        {
            // Arrange
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");
            var user = new User
            {
                Username = "user1",
                Password = hashedPassword
            };

            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetUserByUsernameAsync("user1")).ReturnsAsync(user);
            var service = new UserService(mockRepo.Object, NullLogger<UserService>.Instance);

            // Act
            var result = await service.LoginAsync("user1", "wrongPassword");

            // Assert
            Assert.Null(result);
        }
    }
}