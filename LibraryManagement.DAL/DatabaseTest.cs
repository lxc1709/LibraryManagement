using Microsoft.Data.SqlClient;

namespace LibraryManagement.DAL;

public static class DatabaseTest
{
    public static async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var connection = DbConnectionFactory.CreateConnection();
            await connection.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static async Task<string> TestConnectionDetailsAsync()
    {
        try
        {
            using var connection = DbConnectionFactory.CreateConnection();
            await connection.OpenAsync();

            return "Kết nối SQL Server thành công!";
        }
        catch (Exception ex)
        {
            return "Kết nối thất bại: " + ex.Message;
        }
    }
}