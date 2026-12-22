using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace SmartCampusManagementSystem
{
    public static class SecurityHelper
    {
        public static string GenerateSalt()
        {
            byte[] bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(bytes);
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        public static string GenerateTempPassword(int length = 10)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
            byte[] data = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(data);

            StringBuilder sb = new StringBuilder(length);
            foreach (byte b in data)
                sb.Append(chars[b % chars.Length]);

            return sb.ToString();
        }

        public static string HashPassword(string plainPassword, string salt)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] input = Encoding.UTF8.GetBytes((salt ?? "") + (plainPassword ?? ""));
                byte[] hash = sha.ComputeHash(input);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString().ToLower();
            }
        }

        public static bool VerifyPassword(string plainPassword, string salt, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;
            string computed = HashPassword(plainPassword, salt);
            return string.Equals(computed, storedHash, StringComparison.OrdinalIgnoreCase);
        }

        public static string GetRolePrefix(string designation)
        {
            switch ((designation ?? "").Trim())
            {
                case "Principal": return "principal";
                case "Accountant": return "accountant";
                case "Admission Officer": return "admission";
                case "Exam Officer": return "exam";
                case "Hostel Warden": return "warden";
                case "Transport Incharge": return "transport";
                case "Teacher": return "teacher";
                case "Security Staff": return "security";
                default: return "staff";
            }
        }

        public static (string Username, string TempPassword) GenerateEmployeeCredentials(SqlConnection con, SqlTransaction tx, string designation)
        {
            string prefix = GetRolePrefix(designation);
            string tempPass = GenerateTempPassword(10);
            int counter = 1;

            while (true)
            {
                string candidate = prefix + counter.ToString("D2");
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @u", con, tx))
                {
                    cmd.Parameters.AddWithValue("@u", candidate);
                    int exists = Convert.ToInt32(cmd.ExecuteScalar());
                    if (exists == 0)
                        return (candidate, tempPass);
                }
                counter++;
            }
        }
    }
}