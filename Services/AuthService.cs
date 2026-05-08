using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using LurieNikitaMoneyManager.Helpers;

namespace LurieNikitaMoneyManager.Services
{
    public class AuthService : IAuthService
    {
        public async Task<bool> RegisterAsync(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            string hash = PasswordHasher.HashPassword(password);
            string query = @"INSERT INTO Users (Username, PasswordHash, Email, CreatedAt, IsActive) 
                             VALUES (@Username, @PasswordHash, @Email, GETDATE(), 1)";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", hash);
                cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);

                try
                {
                    conn.Open();
                    await cmd.ExecuteNonQueryAsync();
                    return true;
                }
                catch (SqlException ex) when (ex.Number == 2627) // Нарушение уникальности
                {
                    return false;
                }
                catch
                {
                    return false;
                }
            }
        }

        public async Task<int> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return 0;

            string query = "SELECT Id, PasswordHash, IsActive FROM Users WHERE Username = @Username";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);

                try
                {
                    conn.Open();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            bool isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                            if (!isActive) return 0;

                            string storedHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
                            if (PasswordHasher.VerifyPassword(password, storedHash))
                            {
                                return reader.GetInt32(reader.GetOrdinal("Id"));
                            }
                        }
                    }
                    return 0;
                }
                catch
                {
                    return 0;
                }
            }
        }
    }
}