using StockExchange.Business.Interfaces;
using StockExchange.Business.Domain;
namespace StockExchange.Business.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> RegisterUserAsync(string username, string email, string password)
        {
                if (await _userRepository.ExistsAsync(username))
                {
                    return false;
                }

                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
                var user = new User
                {
                    Username = username,
                    Email = email,
                    Password = hashedPassword
                };

                await _userRepository.AddUserAsync(user);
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
            return await _userRepository.GetAllUsersAsync();
        }
    }
}