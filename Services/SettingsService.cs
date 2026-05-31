using ArturAyrapetyanMoneyManager.Helpers;
using Microsoft.Data.SqlClient;
using System;
using System.Threading.Tasks;

namespace ArturAyrapetyanMoneyManager.Services
{
    public class SettingsService
    {
        public async Task<bool> DeleteAccountAsync(int userId)
        {
            using (var conn = DatabaseConnection.GetSqlConnection())
            {
                await conn.OpenAsync();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Транзакции
                    using (var cmd1 = new SqlCommand(@"
                        DELETE FROM Transactions 
                        WHERE AccountId IN (SELECT Id FROM Accounts WHERE UserId = @Id) 
                           OR CategoryId IN (SELECT Id FROM Categories WHERE UserId = @Id)", conn, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@Id", userId);
                        await cmd1.ExecuteNonQueryAsync();
                    }

                    // 2. Напоминания
                    using (var cmd2 = new SqlCommand("DELETE FROM Reminders WHERE UserId = @Id", conn, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@Id", userId);
                        await cmd2.ExecuteNonQueryAsync();
                    }

                    // 3. Счета
                    using (var cmd3 = new SqlCommand("DELETE FROM Accounts WHERE UserId = @Id", conn, transaction))
                    {
                        cmd3.Parameters.AddWithValue("@Id", userId);
                        await cmd3.ExecuteNonQueryAsync();
                    }

                    // 4. Категории
                    using (var cmd4 = new SqlCommand("DELETE FROM Categories WHERE UserId = @Id", conn, transaction))
                    {
                        cmd4.Parameters.AddWithValue("@Id", userId);
                        await cmd4.ExecuteNonQueryAsync();
                    }

                    // 5. Пользователь
                    using (var cmd5 = new SqlCommand("DELETE FROM Users WHERE Id = @Id", conn, transaction))
                    {
                        cmd5.Parameters.AddWithValue("@Id", userId);
                        await cmd5.ExecuteNonQueryAsync();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    System.Diagnostics.Debug.WriteLine($"Ошибка удаления аккаунта: {ex.Message}");
                    return false;
                }
            }
        }
    }
}