using StockExchange.Business.Interfaces;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using System.Threading.Tasks;

namespace StockExchange.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> RegisterUserAsync(string username, string email, string password)
        {
            if (await _userRepository.ExistsAsync(username))
                return false;

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new UserEntity
            {
                Username = username,
                Email = email,
                Password = hashedPassword
            };

            await _userRepository.AddUserAsync(user);
            return true;
        }

        public async Task<UserEntity?> LoginAsync(string username, string password)
        {
            var user = await _userRepository.GetUserByUsernameAsync(username);

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return user;
            }

            return null;
        }
    }
}