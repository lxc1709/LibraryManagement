using System.Configuration;
using System.Data.SqlClient;

namespace LibraryManagement.Data
{
    public static class Db
    {
        public static string ConnectionString => ConfigurationManager.ConnectionStrings["LibraryDb"].ConnectionString;
        public static SqlConnection CreateConnection() => new SqlConnection(ConnectionString);
    }
}
