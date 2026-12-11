using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.DAL.Repositories
{
    public class ReaderRepository : BaseDAL
    {
        // 1. Lấy toàn bộ danh sách độc giả
        public List<Reader> GetAll()
        {
            string query = @"
                SELECT MaDocGia, HoTen, NgaySinh, GioiTinh,
                       SoDienThoai, DiaChi, Email,
                       NgayDangKy, DangHoatDong
                FROM DocGia
                ORDER BY MaDocGia DESC";

            DataTable table = ExecuteQuery(query);

            List<Reader> readers = new List<Reader>();

            foreach (DataRow row in table.Rows)
            {
                readers.Add(MapReader(row));
            }

            return readers;
        }

        // 2. Tìm kiếm độc giả theo mã, họ tên hoặc số điện thoại
        public List<Reader> Search(string keyword)
        {
            string query = @"
                SELECT MaDocGia, HoTen, NgaySinh, GioiTinh,
                       SoDienThoai, DiaChi, Email,
                       NgayDangKy, DangHoatDong
                FROM DocGia
                WHERE CAST(MaDocGia AS VARCHAR(20)) LIKE @Keyword
                   OR HoTen LIKE @Keyword
                   OR SoDienThoai LIKE @Keyword
                ORDER BY MaDocGia DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Keyword", "%" + (keyword ?? "") + "%")
            };

            DataTable table = ExecuteQuery(query, parameters);

            List<Reader> readers = new List<Reader>();

            foreach (DataRow row in table.Rows)
            {
                readers.Add(MapReader(row));
            }

            return readers;
        }

        // 3. Thêm độc giả mới
        public int Add(Reader reader)
        {
            string query = @"
                INSERT INTO DocGia
                (
                    HoTen, NgaySinh, GioiTinh,
                    SoDienThoai, DiaChi, Email,
                    NgayDangKy, DangHoatDong
                )
                OUTPUT INSERTED.MaDocGia
                VALUES
                (
                    @HoTen, @NgaySinh, @GioiTinh,
                    @SoDienThoai, @DiaChi, @Email,
                    @NgayDangKy, @DangHoatDong
                )";

            SqlParameter[] parameters =
            {
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100)
                {
                    Value = reader.FullName
                },
                new SqlParameter("@NgaySinh", SqlDbType.Date)
                {
                    Value = (object?)reader.DateOfBirth ?? DBNull.Value
                },
                new SqlParameter("@GioiTinh", SqlDbType.NVarChar, 10)
                {
                    Value = (object?)reader.Gender ?? DBNull.Value
                },
                new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 20)
                {
                    Value = (object?)reader.Phone ?? DBNull.Value
                },
                new SqlParameter("@DiaChi", SqlDbType.NVarChar, 250)
                {
                    Value = (object?)reader.Address ?? DBNull.Value
                },
                new SqlParameter("@Email", SqlDbType.VarChar, 100)
                {
                    Value = (object?)reader.Email ?? DBNull.Value
                },
                new SqlParameter("@NgayDangKy", SqlDbType.Date)
                {
                    Value = reader.RegisterDate == default
                        ? DateTime.Today
                        : reader.RegisterDate.Date
                },
                new SqlParameter("@DangHoatDong", SqlDbType.Bit)
                {
                    Value = reader.IsActive
                }
            };

            DataTable result = ExecuteQuery(query, parameters);

            if (result.Rows.Count == 0)
                return 0;

            return Convert.ToInt32(result.Rows[0][0]);
        }

        // 4. Cập nhật thông tin độc giả
        public bool Update(Reader reader)
        {
            string query = @"
                UPDATE DocGia
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    SoDienThoai = @SoDienThoai,
                    DiaChi = @DiaChi,
                    Email = @Email,
                    DangHoatDong = @DangHoatDong
                WHERE MaDocGia = @MaDocGia";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaDocGia", SqlDbType.Int)
                {
                    Value = reader.ReaderID
                },
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100)
                {
                    Value = reader.FullName
                },
                new SqlParameter("@NgaySinh", SqlDbType.Date)
                {
                    Value = (object?)reader.DateOfBirth ?? DBNull.Value
                },
                new SqlParameter("@GioiTinh", SqlDbType.NVarChar, 10)
                {
                    Value = (object?)reader.Gender ?? DBNull.Value
                },
                new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 20)
                {
                    Value = (object?)reader.Phone ?? DBNull.Value
                },
                new SqlParameter("@DiaChi", SqlDbType.NVarChar, 250)
                {
                    Value = (object?)reader.Address ?? DBNull.Value
                },
                new SqlParameter("@Email", SqlDbType.VarChar, 100)
                {
                    Value = (object?)reader.Email ?? DBNull.Value
                },
                new SqlParameter("@DangHoatDong", SqlDbType.Bit)
                {
                    Value = reader.IsActive
                }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }

        // 5. Ngừng hoạt động độc giả
        public bool Deactivate(int readerID)
        {
            string query = @"
                UPDATE DocGia
                SET DangHoatDong = 0
                WHERE MaDocGia = @MaDocGia";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaDocGia", SqlDbType.Int)
                {
                    Value = readerID
                }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }

        // 6. Kích hoạt lại độc giả
        public bool Activate(int readerID)
        {
            string query = @"
                UPDATE DocGia
                SET DangHoatDong = 1
                WHERE MaDocGia = @MaDocGia";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaDocGia", SqlDbType.Int)
                {
                    Value = readerID
                }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }

        // 7. Xóa vĩnh viễn độc giả
        // Chỉ xóa nếu chưa có phiếu mượn và chưa liên kết tài khoản
        public bool Delete(int readerID)
        {
            string query = @"
                DELETE FROM DocGia
                WHERE MaDocGia = @MaDocGia

                AND NOT EXISTS
                (
                    SELECT 1
                    FROM PhieuMuon
                    WHERE PhieuMuon.MaDocGia = DocGia.MaDocGia
                )

                AND NOT EXISTS
                (
                    SELECT 1
                    FROM TaiKhoan
                    WHERE TaiKhoan.MaDocGia = DocGia.MaDocGia
                )";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaDocGia", SqlDbType.Int)
                {
                    Value = readerID
                }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }

        // 8. Chuyển dữ liệu từ DataRow sang Reader
        private Reader MapReader(DataRow row)
        {
            return new Reader
            {
                ReaderID = Convert.ToInt32(row["MaDocGia"]),
                FullName = Convert.ToString(row["HoTen"]) ?? "",

                DateOfBirth = row["NgaySinh"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(row["NgaySinh"]),

                Gender = row["GioiTinh"] == DBNull.Value
                    ? null
                    : Convert.ToString(row["GioiTinh"]),

                Phone = row["SoDienThoai"] == DBNull.Value
                    ? null
                    : Convert.ToString(row["SoDienThoai"]),

                Address = row["DiaChi"] == DBNull.Value
                    ? null
                    : Convert.ToString(row["DiaChi"]),

                Email = row["Email"] == DBNull.Value
                    ? null
                    : Convert.ToString(row["Email"]),

                RegisterDate = Convert.ToDateTime(row["NgayDangKy"]),
                IsActive = Convert.ToBoolean(row["DangHoatDong"])
            };
        }
    }
}