using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Domain
{
    public class User
    {
        public int Id { get; private set; }
        public string UserName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }

        public static User Register(string userName, string email, string password)
        {
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Invalid input for registration.");
            }

            var user = new User
            {
                UserName = userName,
                Email = email,
                PasswordHash = HashPassword(password) 
            };


            return user;
        }

        private static string HashPassword(string password)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
        }

        public bool ValidatePassword(string password)
        {
            return PasswordHash == HashPassword(password);
        }
    }
}
