using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace DailyCashBook.Helpers
{
    public static class DatabaseHelper
    {
        public static string ConnectionString => ConfigurationManager.ConnectionStrings["DailyCashBookDb"].ConnectionString;

        // Hash a password using SHA256 and return Base64 string (same as frmNewEmp.HashPassword)
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return System.Convert.ToBase64String(hashedBytes);
            }
        }
    }

    public static class Session
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Tel { get; set; }
        public static string Role { get; set; }
    }
}
