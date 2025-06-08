using System;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class UserRepositoryTests
    {
        private const string ConnectionString = "server=localhost;port=3306;database=stock_exchangetest;user=root;password=;";

        private UserRepository GetRepository()
        {
            return new UserRepository(ConnectionString);
        }

        [Fact]
        public async Task AddUserAsync_WithValidUser_AddsUser()
        {
            // Arrange
            var repo = GetRepository();
            string uniqueUsername = "testuser_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            var user = new User
            {
                Username = uniqueUsername,
                Email = uniqueUsername + "@example.com",
                Password = "testpassword123"
            };

            // Act
            await repo.AddUserAsync(user);
            var exists = await repo.ExistsAsync(user.Username);

            // Assert
            Assert.True(exists);
        }

        [Fact]
        public async Task GetUserByUsernameAsync_WithExistingUser_ReturnsUser()
        {
            // Arrange
            var repo = GetRepository();
            string uniqueUsername = "user_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            var user = new User
            {
                Username = uniqueUsername,
                Email = "getuser@example.com",
                Password = "secure123"
            };
            await repo.AddUserAsync(user);

            // Act
            var retrieved = await repo.GetUserByUsernameAsync(user.Username);

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal(user.Username, retrieved.Username);
            Assert.Equal(user.Email, retrieved.Email);
            Assert.Equal(user.Password, retrieved.Password); 
        }

        [Fact]
        public async Task GetUserByUsernameAsync_WithNonExistentUser_ReturnsNull()
        {
            // Arrange
            var repo = GetRepository();
            string fakeUsername = "nonexistent_" + Guid.NewGuid().ToString("N");

            // Act
            var result = await repo.GetUserByUsernameAsync(fakeUsername);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task ExistsAsync_WithExistingUser_ReturnsTrue()
        {
            // Arrange
            var repo = GetRepository();
            string uniqueUsername = "existuser_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            var user = new User
            {
                Username = uniqueUsername,
                Email = "exists@example.com",
                Password = "exists123"
            };
            await repo.AddUserAsync(user);

            // Act
            var result = await repo.ExistsAsync(user.Username);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ExistsAsync_WithNonExistentUser_ReturnsFalse()
        {
            // Arrange
            var repo = GetRepository();
            string unknownUsername = "ghost_" + Guid.NewGuid().ToString("N");

            // Act
            var exists = await repo.ExistsAsync(unknownUsername);

            // Assert
            Assert.False(exists);
        }
    }
}
