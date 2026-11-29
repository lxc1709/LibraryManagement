using System.Data.SqlClient;

namespace LibraryManagement.Data
{
    public class AuthRepository
    {
        public bool Login(string username, string password)
        {
            const string sql = "SELECT COUNT(*) FROM Users WHERE Username=@u AND PasswordHash=@p AND IsActive=1";
            using (var cn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password); // demo học phần; xem README về bảo mật mật khẩu
                cn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}
