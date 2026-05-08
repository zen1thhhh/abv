using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;  // 🔥 Важно: именно Microsoft, не System!

namespace LurieNikitaMoneyManager.Helpers
{
    public static class DatabaseConnection
    {
        // ⚠️ Замените "Server=.\SQLEXPRESS" на имя вашего сервера
        private static readonly string ConnectionString =
            @"Server=nikita;Database=MoneyManagerDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
