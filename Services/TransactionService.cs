using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ArturAyrapetyanMoneyManager.Helpers;
using ArturAyrapetyanMoneyManager.Models;

namespace ArturAyrapetyanMoneyManager.Services
{
    public class TransactionService
    {
        public async Task<List<TransactionModel>> GetTransactionsAsync(int userId)
        {
            var list = new List<TransactionModel>();
            string query = @"
                SELECT t.Id, t.Date, c.Name AS CategoryName, t.Type, t.Amount 
                FROM Transactions t
                INNER JOIN Categories c ON t.CategoryId = c.Id
                WHERE t.UserId = @UserId
                ORDER BY t.Date DESC";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new TransactionModel
                        {
                            Id = reader.GetInt32(0),
                            Date = reader.GetDateTime(1),
                            CategoryName = reader.GetString(2),
                            Type = reader.GetString(3),
                            Amount = Convert.ToDouble(reader.GetValue(4))
                        });
                    }
                }
            }
            return list;
        }

        public async Task<bool> DeleteTransactionAsync(int transactionId)
        {
            string query = "DELETE FROM Transactions WHERE Id = @Id";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", transactionId);

                try
                {
                    await conn.OpenAsync();
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка удаления транзакции: {ex.Message}");
                    return false;
                }
            }
        }

        public async Task<bool> AddTransactionAsync(int userId, string categoryName, string amountStr, string type, DateTime date, string description, string currency)
        {
            if (!decimal.TryParse(amountStr, out decimal amount) || amount <= 0) return false;

            try
            {
                using (var conn = DatabaseConnection.GetSqlConnection())
                {
                    await conn.OpenAsync();

                    int categoryId = await GetOrCreateCategoryIdAsync(conn, userId, categoryName, type);
                    int accountId = await GetOrCreateDefaultAccountAsync(conn, userId);

                    string query = @"INSERT INTO Transactions (UserId, AccountId, CategoryId, Amount, Type, Date, Description, Currency) 
                             VALUES (@UserId, @AccountId, @CategoryId, @Amount, @Type, @Date, @Description, @Currency)";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@AccountId", accountId);
                        cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@Type", type);
                        cmd.Parameters.AddWithValue("@Date", date);
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description);
                        cmd.Parameters.AddWithValue("@Currency", currency);

                        await cmd.ExecuteNonQueryAsync();
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка добавления транзакции: {ex.Message}");
                return false;
            }
        }

        private async Task<int> GetOrCreateCategoryIdAsync(SqlConnection conn, int userId, string name, string type)
        {
            string checkQuery = "SELECT Id FROM Categories WHERE Name = @Name AND Type = @Type AND (UserId = @UserId OR UserId IS NULL)";
            int categoryId = 0;

            using (var cmd = new SqlCommand(checkQuery, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Type", type);
                cmd.Parameters.AddWithValue("@UserId", userId);

                object result = await cmd.ExecuteScalarAsync();
                if (result != null)
                {
                    categoryId = (int)result;
                }
                else
                {
                    string insertQuery = "INSERT INTO Categories (Name, Type, UserId, IsDefault) OUTPUT INSERTED.Id VALUES (@Name, @Type, @UserId, 0)";
                    using (var insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Name", name);
                        insertCmd.Parameters.AddWithValue("@Type", type);
                        insertCmd.Parameters.AddWithValue("@UserId", userId);
                        categoryId = (int)await insertCmd.ExecuteScalarAsync();
                    }
                }
            }
            return categoryId;
        }

        private async Task<int> GetOrCreateDefaultAccountAsync(SqlConnection conn, int userId)
        {
            string checkQuery = "SELECT TOP 1 Id FROM Accounts WHERE UserId = @UserId";

            using (var cmd = new SqlCommand(checkQuery, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                object result = await cmd.ExecuteScalarAsync();

                if (result != null)
                {
                    return (int)result;
                }
                else
                {
                    string insertQuery = "INSERT INTO Accounts (UserId, Name, Currency, CurrentBalance) OUTPUT INSERTED.Id VALUES (@UserId, @Name, @Currency, 0)";
                    using (var insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@UserId", userId);
                        insertCmd.Parameters.AddWithValue("@Name", "Основной счет");
                        insertCmd.Parameters.AddWithValue("@Currency", "RUB");
                        return (int)await insertCmd.ExecuteScalarAsync();
                    }
                }
            }
        }
    }
}