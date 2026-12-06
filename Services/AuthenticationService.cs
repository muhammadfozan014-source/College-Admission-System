using ITMCollege.DataAccess;
using ITMCollege.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace ITMCollege.Services
{
    public class AuthenticationService
    {
        public static AuthResult AuthenticateAdmin(string username, string password)
        {
            try
            {
                string query = "SELECT * FROM Admin WHERE Username = @Username AND IsActive = 1";
                DataTable dt = DatabaseConnection.ExecuteQuery(query,
                    new SqlParameter("@Username", username));

                if (dt.Rows.Count == 0)
                    return new AuthResult { Success = false, Message = "Invalid username or password" };

                DataRow row = dt.Rows[0];
                string storedHash = row["PasswordHash"].ToString();

                // For demo: comparing plain text (in production, use bcrypt)
                if (VerifyPassword(password, storedHash))
                {
                    // Update last login
                    string updateQuery = "UPDATE Admin SET LastLogin = @LastLogin WHERE AdminID = @AdminID";
                    DatabaseConnection.ExecuteNonQuery(updateQuery,
                        new SqlParameter("@LastLogin", DateTime.Now),
                        new SqlParameter("@AdminID", (int)row["AdminID"]));

                    return new AuthResult
                    {
                        Success = true,
                        Message = "Login successful",
                        AdminID = (int)row["AdminID"],
                        AdminName = row["Username"].ToString()
                    };
                }

                return new AuthResult { Success = false, Message = "Invalid username or password" };
            }
            catch (Exception ex)
            {
                return new AuthResult { Success = false, Message = ex.Message };
            }
        }

        private static bool VerifyPassword(string password, string hash)
        {
            // In production, use bcrypt for proper password hashing
            // This is a simple comparison for demonstration
            return HashPassword(password) == hash;
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
        }
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int AdminID { get; set; }
        public string AdminName { get; set; }
    }
}
