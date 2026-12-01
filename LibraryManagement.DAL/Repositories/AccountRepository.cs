
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.DAL.Repositories
{
    public class AccountRepository : BaseDAL
    {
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
