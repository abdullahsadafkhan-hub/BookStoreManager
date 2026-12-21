using System.Data.SqlClient;

namespace BookStoreManager.Data
{
    public static class DatabaseHelper
    {
        public static string ConnStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=BookStoreDB;Integrated Security=True;";

        public static SqlConnection GetConnection() => new SqlConnection(ConnStr);
    }
}