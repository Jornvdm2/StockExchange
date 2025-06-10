using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; 
using StockExchange.Data.Entities;
using StockExchange.Business.Interfaces;
using StockExchange.Data;
using StockExchange.Business.Domain;


namespace StockExchange.Data.Repositories
{
    public class UserRepository : Database, IUserRepository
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
                        var entity = new UserEntity
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Username = reader["Username"].ToString(),
                            Email = reader["Email"].ToString(),
                            Password = reader["Password"].ToString(),
                            Role = reader["Role"].ToString()
                        };

                        return new User
                        {
                            Id = entity.Id,
                            Username = entity.Username,
                            Email = entity.Email,
                            Password = entity.Password,
                            Role = entity.Role
                        };
                    }
                }
            }
            return null;
        }

        public async Task AddUserAsync(User user)
        {
            var entity = new UserEntity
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
    }
}

