using StockExchange.Business.Interfaces;
using System.Threading.Tasks;
using StockExchange.Business.Domain;
using Microsoft.Extensions.Logging;
namespace StockExchange.Business.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;
        public UserService(IUserRepository userRepository, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<bool> RegisterUserAsync(string username, string email, string password)
        {
            try
            {
                if (await _userRepository.ExistsAsync(username))
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during user registration...");
                throw new InvalidOperationException("Error checking if user exists", ex);
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User
            {
                Username = username,
                Email = email,
                Password = hashedPassword
            };
            try
            {
                await _userRepository.AddUserAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during user registration...");
                throw new InvalidOperationException("Error adding new user to database", ex);
            }
            return true;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _userRepository.GetUserByUsernameAsync(username);
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return user;
            }
            return null; 
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                return await _userRepository.GetAllUsersAsync();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Unexpected error getting users...");
                throw new InvalidOperationException("Error getting users from database", ex);
            }
        }
    }
}