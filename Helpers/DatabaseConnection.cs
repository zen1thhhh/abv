using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;  

namespace ArturAyrapetyanMoneyManager.Helpers
{
    public static class DatabaseConnection
    {
        private static readonly string ConnectionString =
            @"Server=DESKTOP-C6J9CD1;Database=MoneyManagerDB2;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
