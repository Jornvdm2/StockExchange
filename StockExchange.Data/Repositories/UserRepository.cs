using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; 
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using StockExchange.Data;

public class UserRepository : Database, IUserRepository
{
    public UserRepository(string connectionString) : base(connectionString) { }

    public async Task<UserEntity> GetUserByUsernameAsync(string username)
    {
        using (MySqlConnection conn = new MySqlConnection(_connectionString))
        {
            string query = "SELECT Id, Username, Email, Password FROM `User` WHERE Username = @Username";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", username);

            await conn.OpenAsync();
            using (MySqlDataReader reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    return new UserEntity
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Username = reader["Username"].ToString(),
                        Email = reader["Email"].ToString(),
                        Password = reader["Password"].ToString()
                    };
                }
            }
        }
        return null;
    }

    public async Task AddUserAsync(UserEntity user)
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

