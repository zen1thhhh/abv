using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using LurieNikitaMoneyManager.Helpers;
using LurieNikitaMoneyManager.Models;

namespace LurieNikitaMoneyManager.Services
{
    public class ReportsService
    {
        public async Task<List<CategoryStat>> GetStatsByCategoryAsync(int userId, string type, DateTime startDate, DateTime endDate)
        {
            var stats = new List<CategoryStat>();
            // Исправленный запрос: ISNULL защищает от NULL, явный SUM
            string query = @"
                SELECT c.Name, ISNULL(SUM(t.Amount), 0) AS Total 
                FROM Transactions t
                INNER JOIN Categories c ON t.CategoryId = c.Id
                WHERE t.UserId = @UserId 
                  AND t.Type = @Type 
                  AND t.Date >= @Start AND t.Date <= @End
                GROUP BY c.Name";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Type", type); // "Income" или "Expense"
                cmd.Parameters.AddWithValue("@Start", startDate);
                cmd.Parameters.AddWithValue("@End", endDate);

                try
                {
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            stats.Add(new CategoryStat
                            {
                                CategoryName = reader.GetString(0),
                                TotalAmount = Convert.ToDouble(reader.GetValue(1))
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"SQL Error in GetStats: {ex.Message}");
                }
            }
            return stats;
        }

        public async Task<double> GetTotalSumAsync(int userId, string type, DateTime startDate, DateTime endDate)
        {
            string query = @"
                SELECT ISNULL(SUM(Amount), 0) 
                FROM Transactions 
                WHERE UserId = @UserId 
                  AND Type = @Type 
                  AND Date >= @Start AND Date <= @End";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Type", type);
                cmd.Parameters.AddWithValue("@Start", startDate);
                cmd.Parameters.AddWithValue("@End", endDate);

                try
                {
                    await conn.OpenAsync();
                    var result = await cmd.ExecuteScalarAsync();
                    return Convert.ToDouble(result);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"SQL Error in GetTotal: {ex.Message}");
                    return 0;
                }
            }
        }

        public async Task<List<ReportItemModel>> GetDetailedReportAsync(int userId, DateTime startDate, DateTime endDate)
        {
            var items = new List<ReportItemModel>();
            string query = @"
                SELECT t.Date, c.Name AS CategoryName, t.Type, t.Amount 
                FROM Transactions t
                INNER JOIN Categories c ON t.CategoryId = c.Id
                WHERE t.UserId = @UserId 
                  AND t.Date >= @Start AND t.Date <= @End
                ORDER BY t.Date DESC";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Start", startDate);
                cmd.Parameters.AddWithValue("@End", endDate);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        items.Add(new ReportItemModel
                        {
                            Date = reader.GetDateTime(0),
                            CategoryName = reader.GetString(1),
                            Type = reader.GetString(2),
                            Amount = Convert.ToDouble(reader.GetValue(3))
                        });
                    }
                }
            }
            return items;
        }
    }
}