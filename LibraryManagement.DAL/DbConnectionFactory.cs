using Microsoft.Data.SqlClient;
using System;

namespace LibraryManagement.DAL
{
    public class DbConnectionFactory
    {
        private static readonly string _connectionString = GetConnectionString();

        private static string GetConnectionString()
        {
            string? configured = Environment.GetEnvironmentVariable("LIBRARYMANAGEMENT_CONNECTION_STRING");
            return string.IsNullOrWhiteSpace(configured)
                ? "Server=LXCUONG\\SQLEXPRESS;Database=LibraryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
                : configured;
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
