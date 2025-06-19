using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; 
using StockExchange.Business.Interfaces;
using StockExchange.Data;
using StockExchange.Business.Domain;
using Microsoft.Extensions.Logging;


namespace StockExchange.Data.Repositories
{
    public class UserRepository : DatabaseConfig, IUserRepository
    {
        private readonly ILogger<UserRepository> _logger;
        public UserRepository(string connectionString, ILogger<UserRepository> logger) : base(connectionString) 
        {
            _logger = logger;
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    string query = "SELECT Id, Username, Email, Password, Role FROM `User` WHERE Username = @Username";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", username);

                    await conn.OpenAsync();
                    using (MySqlDataReader reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
                return null;
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Failed to get user {Username}", username);
                throw;
            }
        }

        public async Task AddUserAsync(User user)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    string query = "INSERT INTO `User` (Username, Email, Password) VALUES (@Username, @Email, @Password)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", user.Username);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Password", user.Password);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add user {Username}", user.Username);
                throw; 
            }
        }


        public async Task<bool> ExistsAsync(string username)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    string query = "SELECT COUNT(*) FROM `User` WHERE Username = @Username";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", username);

                    await conn.OpenAsync();
                    object result = await cmd.ExecuteScalarAsync();
                    int count = Convert.ToInt32(result);
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check if user exists: {Username}", username);
                throw;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    string query = "SELECT Id, Username, Email FROM `User` WHERE Role = 'user'";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    var result = new List<User>();
                    await conn.OpenAsync();
                    using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            result.Add(new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString()
                            });
                        }
                    }
                    return result;
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Failed to get all users");
                throw;
            }
        }
    }
}

