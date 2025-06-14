using System;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class UserRepositoryTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly IUserRepository _repo;

        public UserRepositoryTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _repo = _fixture.GetUserRepository();
        }

        [Fact]
        public async Task AddUserAsync_WithValidUser_AddsUser()
        {
            // Arrange
            string uniqueUsername = "testuser_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            var user = new User
            {
                Username = uniqueUsername,
                Email = uniqueUsername + "@example.com",
                Password = "testpassword123"
            };

            // Act
            await _repo.AddUserAsync(user);
            var exists = await _repo.ExistsAsync(user.Username);

            // Assert
            Assert.True(exists);
        }

        [Fact]
        public async Task GetUserByUsernameAsync_WithExistingUser_ReturnsUser()
        {
            // Arrange
            string uniqueUsername = "user_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            var user = new User
            {
                Username = uniqueUsername,
                Email = "getuser@example.com",
                Password = "secure123"
            };
            await _repo.AddUserAsync(user);

            // Act
            var retrieved = await _repo.GetUserByUsernameAsync(user.Username);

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
            string fakeUsername = "nonexistent_" + Guid.NewGuid().ToString("N");

            // Act
            var result = await _repo.GetUserByUsernameAsync(fakeUsername);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task ExistsAsync_WithExistingUser_ReturnsTrue()
        {
            // Arrange
            string uniqueUsername = "existuser_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            var user = new User
            {
                Username = uniqueUsername,
                Email = "exists@example.com",
                Password = "exists123"
            };
            await _repo.AddUserAsync(user);

            // Act
            var result = await _repo.ExistsAsync(user.Username);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ExistsAsync_WithNonExistentUser_ReturnsFalse()
        {
            // Arrange
            string unknownUsername = "ghost_" + Guid.NewGuid().ToString("N");

            // Act
            var exists = await _repo.ExistsAsync(unknownUsername);

            // Assert
            Assert.False(exists);
        }
    }
}
