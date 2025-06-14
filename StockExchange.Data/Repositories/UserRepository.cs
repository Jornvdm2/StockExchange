using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; 
using StockExchange.Business.Interfaces;
using StockExchange.Data;
using StockExchange.Business.Domain;


namespace StockExchange.Data.Repositories
{
    public class UserRepository : DatabaseConfig, IUserRepository
    {
        public UserRepository(string connectionString) : base(connectionString) { }

        public async Task<User> GetUserByUsernameAsync(string username)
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

        public async Task AddUserAsync(User user)
        {
            var entity = new User
            {
                Username = user.Username,
                Email = user.Email,
                Password = user.Password
            };
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO `User` (Username, Email, Password) VALUES (@Username, @Email, @Password)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", entity.Username);
                cmd.Parameters.AddWithValue("@Email", entity.Email);
                cmd.Parameters.AddWithValue("@Password", entity.Password);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<bool> ExistsAsync(string username)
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

        public async Task<List<User>> GetAllUsersAsync()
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
    }
}

