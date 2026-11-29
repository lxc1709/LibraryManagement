using Microsoft.Data.SqlClient;

namespace LibraryManagement.DAL
{
    public class DbConnectionFactory
    {
        private static string _connectionString =
            "Server=LXCUONG\\SQLEXPRESS;Database=LibraryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}