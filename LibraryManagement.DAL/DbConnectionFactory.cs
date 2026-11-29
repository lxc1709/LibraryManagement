using Microsoft.Data.SqlClient;
namespace LibraryManagement.DAL;
public static class DbConnectionFactory
{
    static string _connectionString = "Server=LXCUONG\\SQLEXPRESS;Database=LibraryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";
    public static void SetConnectionString(string connectionString) => _connectionString = connectionString;
    public static SqlConnection CreateConnection() => new SqlConnection(_connectionString);
}
