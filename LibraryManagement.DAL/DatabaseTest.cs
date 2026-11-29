using Microsoft.Data.SqlClient;
namespace LibraryManagement.DAL;
public static class DatabaseTest
{
    public static async Task<bool> TestConnectionAsync()
    {
        try { using var connection = DbConnectionFactory.CreateConnection(); await connection.OpenAsync(); return true; }
        catch { return false; }
    }
}
