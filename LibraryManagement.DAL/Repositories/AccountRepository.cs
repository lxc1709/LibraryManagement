using System;
using System.Data;
using Microsoft.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.DAL.Repositories
{
    public class AccountRepository : BaseDAL
    {
        // Lấy tài khoản theo tên đăng nhập
        public Account? GetByUsername(string username)
        {
            string query = @"
                SELECT MaTaiKhoan,
                       TenDangNhap,
                       MatKhauHash,
                       VaiTro,
                       DangHoatDong
                FROM TaiKhoan
                WHERE TenDangNhap = @Username";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Username", SqlDbType.VarChar, 50)
                {
                    Value = username
                }
            };

            DataTable table = ExecuteQuery(query, parameters);

            if (table.Rows.Count == 0)
            {
                return null;
            }

            return MapAccount(table.Rows[0]);
        }

        // Lấy tài khoản theo mã
        public Account? GetById(int accountID)
        {
            string query = @"
                SELECT MaTaiKhoan,
                       TenDangNhap,
                       MatKhauHash,
                       VaiTro,
                       DangHoatDong
                FROM TaiKhoan
                WHERE MaTaiKhoan = @AccountID";

            SqlParameter[] parameters =
            {
                new SqlParameter("@AccountID", SqlDbType.Int)
                {
                    Value = accountID
                }
            };

            DataTable table = ExecuteQuery(query, parameters);

            if (table.Rows.Count == 0)
            {
                return null;
            }

            return MapAccount(table.Rows[0]);
        }

        // Cập nhật mật khẩu đã mã hóa
        public bool UpdatePasswordHash(int accountID, string passwordHash)
        {
            string query = @"
                UPDATE TaiKhoan
                SET MatKhauHash = @PasswordHash
                WHERE MaTaiKhoan = @AccountID";

            SqlParameter[] parameters =
            {
                new SqlParameter("@PasswordHash", SqlDbType.VarChar, 255)
                {
                    Value = passwordHash
                },
                new SqlParameter("@AccountID", SqlDbType.Int)
                {
                    Value = accountID
                }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }

        // Chuyển dữ liệu từ DataRow sang Account
        private Account MapAccount(DataRow row)
        {
            return new Account
            {
                AccountID = Convert.ToInt32(row["MaTaiKhoan"]),
                Username = Convert.ToString(row["TenDangNhap"]) ?? "",
                PasswordHash = Convert.ToString(row["MatKhauHash"]) ?? "",
                Role = Convert.ToString(row["VaiTro"]) ?? "",
                IsActive = Convert.ToBoolean(row["DangHoatDong"])
            };
        }
    }
}