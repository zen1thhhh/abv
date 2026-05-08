using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using LurieNikitaMoneyManager.Helpers;
using LurieNikitaMoneyManager.Models;

namespace LurieNikitaMoneyManager.Services
{
    public class CategoryService
    {
        public async Task<List<CategoryModel>> GetCategoriesAsync(int userId)
        {
            var list = new List<CategoryModel>();
            // Забираем пользовательские + системные (где UserId IS NULL)
            string query = @"SELECT Id, Name, Type, IsDefault 
                             FROM Categories 
                             WHERE UserId = @UserId OR UserId IS NULL 
                             ORDER BY Type, Name";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new CategoryModel
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = reader.GetString(2),
                            IsDefault = reader.GetBoolean(3)
                        });
                    }
                }
            }
            return list;
        }

        public async Task<bool> AddCategoryAsync(int userId, string name, string type)
        {
            string query = "INSERT INTO Categories (Name, Type, UserId, IsDefault) VALUES (@Name, @Type, @UserId, 0)";
            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name.Trim());
                cmd.Parameters.AddWithValue("@Type", type);
                cmd.Parameters.AddWithValue("@UserId", userId);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            // Запрещаем удаление системных категорий
            string query = "DELETE FROM Categories WHERE Id = @Id AND IsDefault = 0";
            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }
    }
}