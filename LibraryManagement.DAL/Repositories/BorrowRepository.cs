using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.DAL.Repositories
{
    public class BorrowRepository : BaseDAL
    {
        // 1. Lấy danh sách phiếu mượn
        public List<Borrow> GetAll()
        {
            string query = @"
                SELECT MaPhieuMuon, MaDocGia, MaTaiKhoan,
                       NgayMuon, HanTra, TrangThai
                FROM PhieuMuon
                ORDER BY MaPhieuMuon DESC";

            DataTable table = ExecuteQuery(query);
            List<Borrow> borrows = new List<Borrow>();

            foreach (DataRow row in table.Rows)
            {
                borrows.Add(MapBorrow(row));
            }

            return borrows;
        }

        // 2. Lấy chi tiết của một phiếu mượn
        public List<BorrowDetail> GetDetails(int borrowID)
        {
            string query = @"
                SELECT MaChiTietPhieuMuon, MaPhieuMuon,
                       MaSach, SoLuong, SoLuongDaTra, TrangThai
                FROM ChiTietPhieuMuon
                WHERE MaPhieuMuon = @MaPhieuMuon";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhieuMuon", SqlDbType.Int)
                {
                    Value = borrowID
                }
            };

            DataTable table = ExecuteQuery(query, parameters);
            List<BorrowDetail> details = new List<BorrowDetail>();

            foreach (DataRow row in table.Rows)
            {
                details.Add(MapBorrowDetail(row));
            }

            return details;
        }

        // 3. Tạo phiếu mượn và trừ số lượng sách
        public int CreateBorrow(
            int readerID,
            int accountID,
            DateTime dueDate,
            List<BorrowDetail> details)
        {
            if (readerID <= 0 || accountID <= 0)
                throw new ArgumentException(
                    "Thông tin độc giả hoặc tài khoản không hợp lệ.");

            if (dueDate.Date < DateTime.Today)
                throw new ArgumentException(
                    "Hạn trả không được trước ngày mượn.");

            if (details == null || details.Count == 0)
                throw new ArgumentException(
                    "Phiếu mượn phải có ít nhất một cuốn sách.");

            HashSet<int> bookIDs = new HashSet<int>();

            foreach (BorrowDetail detail in details)
            {
                if (detail.BookID <= 0 || detail.Quantity <= 0)
                    throw new ArgumentException(
                        "Mã sách hoặc số lượng không hợp lệ.");

                if (!bookIDs.Add(detail.BookID))
                    throw new ArgumentException(
                        "Không được thêm trùng một cuốn sách trong phiếu.");
            }

            using (SqlConnection connection = CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Kiểm tra độc giả đang hoạt động
                        string checkReader = @"
                            SELECT COUNT(1)
                            FROM DocGia
                            WHERE MaDocGia = @MaDocGia
                              AND DangHoatDong = 1";

                        using (SqlCommand command = new SqlCommand(
                            checkReader, connection, transaction))
                        {
                            command.Parameters.Add("@MaDocGia", SqlDbType.Int)
                                .Value = readerID;

                            if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                                throw new Exception(
                                    "Độc giả không tồn tại hoặc đã ngừng hoạt động.");
                        }

                        // Kiểm tra tài khoản và quyền lập phiếu mượn
                        string checkAccount = @"
                            SELECT VaiTro
                            FROM TaiKhoan
                            WHERE MaTaiKhoan = @MaTaiKhoan
                              AND DangHoatDong = 1";

                        using (SqlCommand command = new SqlCommand(
                            checkAccount, connection, transaction))
                        {
                            command.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = accountID;

                            object? result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                                throw new Exception(
                                    "Tài khoản không tồn tại hoặc đã ngừng hoạt động.");

                            string role = Convert.ToString(result) ?? "";

                            if (role != "Admin" && role != "Librarian")
                                throw new Exception(
                                    "Tài khoản không có quyền lập phiếu mượn.");
                        }

                        // Tạo phiếu mượn
                        string insertBorrow = @"
                            INSERT INTO PhieuMuon
                                (MaDocGia, MaTaiKhoan, NgayMuon, HanTra, TrangThai)
                            OUTPUT INSERTED.MaPhieuMuon
                            VALUES
                                (@MaDocGia, @MaTaiKhoan, @NgayMuon,
                                 @HanTra, N'Đang mượn')";

                        int borrowID;

                        using (SqlCommand command = new SqlCommand(
                            insertBorrow, connection, transaction))
                        {
                            command.Parameters.Add("@MaDocGia", SqlDbType.Int)
                                .Value = readerID;

                            command.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = accountID;

                            command.Parameters.Add("@NgayMuon", SqlDbType.Date)
                                .Value = DateTime.Today;

                            command.Parameters.Add("@HanTra", SqlDbType.Date)
                                .Value = dueDate.Date;

                            borrowID = Convert.ToInt32(command.ExecuteScalar());
                        }

                        // Thêm từng sách vào chi tiết phiếu mượn
                        foreach (BorrowDetail detail in details)
                        {
                            // Trừ số lượng sách còn lại nếu đủ sách
                            string updateBook = @"
                                UPDATE Sach
                                SET SoLuongCon = SoLuongCon - @SoLuong
                                WHERE MaSach = @MaSach
                                  AND DangHoatDong = 1
                                  AND SoLuongCon >= @SoLuong";

                            using (SqlCommand command = new SqlCommand(
                                updateBook, connection, transaction))
                            {
                                command.Parameters.Add("@MaSach", SqlDbType.Int)
                                    .Value = detail.BookID;

                                command.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = detail.Quantity;

                                if (command.ExecuteNonQuery() == 0)
                                    throw new Exception(
                                        "Sách không tồn tại, đã ngừng hoạt động hoặc không đủ số lượng.");
                            }

                            // Thêm chi tiết phiếu mượn
                            string insertDetail = @"
                                INSERT INTO ChiTietPhieuMuon
                                    (MaPhieuMuon, MaSach, SoLuong,
                                     SoLuongDaTra, TrangThai)
                                VALUES
                                    (@MaPhieuMuon, @MaSach, @SoLuong,
                                     0, N'Đang mượn')";

                            using (SqlCommand command = new SqlCommand(
                                insertDetail, connection, transaction))
                            {
                                command.Parameters.Add("@MaPhieuMuon", SqlDbType.Int)
                                    .Value = borrowID;

                                command.Parameters.Add("@MaSach", SqlDbType.Int)
                                    .Value = detail.BookID;

                                command.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = detail.Quantity;

                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return borrowID;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // 4. Trả sách và lưu lịch sử trả sách
        public bool ReturnBook(int borrowDetailID, int returnQuantity)
        {
            if (borrowDetailID <= 0 || returnQuantity <= 0)
                throw new ArgumentException(
                    "Thông tin trả sách không hợp lệ.");

            using (SqlConnection connection = CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int borrowID;
                        int bookID;
                        int quantity;
                        int returnedQuantity;
                        string borrowStatus;

                        // Lấy thông tin chi tiết phiếu mượn
                        string getDetail = @"
                            SELECT ct.MaPhieuMuon, ct.MaSach,
                                   ct.SoLuong, ct.SoLuongDaTra,
                                   pm.TrangThai AS TrangThaiPhieu
                            FROM ChiTietPhieuMuon ct
                            INNER JOIN PhieuMuon pm
                                ON ct.MaPhieuMuon = pm.MaPhieuMuon
                            WHERE ct.MaChiTietPhieuMuon = @MaChiTiet";

                        using (SqlCommand command = new SqlCommand(
                            getDetail, connection, transaction))
                        {
                            command.Parameters.Add("@MaChiTiet", SqlDbType.Int)
                                .Value = borrowDetailID;

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception(
                                        "Không tìm thấy chi tiết phiếu mượn.");

                                borrowID = Convert.ToInt32(reader["MaPhieuMuon"]);
                                bookID = Convert.ToInt32(reader["MaSach"]);
                                quantity = Convert.ToInt32(reader["SoLuong"]);
                                returnedQuantity =
                                    Convert.ToInt32(reader["SoLuongDaTra"]);

                                borrowStatus =
                                    Convert.ToString(reader["TrangThaiPhieu"]) ?? "";
                            }
                        }

                        if (borrowStatus == "Đã hủy" ||
                            borrowStatus == "Đã trả")
                        {
                            throw new Exception(
                                "Phiếu mượn không còn hiệu lực.");
                        }

                        if (returnQuantity > quantity - returnedQuantity)
                        {
                            throw new Exception(
                                "Số lượng trả vượt quá số sách chưa trả.");
                        }

                        // Ghi lịch sử trả sách
                        // Mỗi lần trả sẽ tạo một bản ghi riêng.
                        // Trả đúng hạn: SoNgayQuaHan = 0.
                        // Trả quá hạn: lưu số ngày quá hạn tại ngày trả.
                        string insertHistory = @"
                            INSERT INTO LichSuTraSach
                            (
                                MaChiTietPhieuMuon,
                                SoLuongTra,
                                NgayTra,
                                SoNgayQuaHan
                            )
                            SELECT
                                ct.MaChiTietPhieuMuon,
                                @SoLuongTra,
                                SYSDATETIME(),
                                CASE
                                    WHEN CAST(GETDATE() AS DATE) > pm.HanTra
                                    THEN DATEDIFF(
                                        DAY,
                                        pm.HanTra,
                                        CAST(GETDATE() AS DATE)
                                    )
                                    ELSE 0
                                END
                            FROM ChiTietPhieuMuon ct
                            INNER JOIN PhieuMuon pm
                                ON ct.MaPhieuMuon = pm.MaPhieuMuon
                            WHERE ct.MaChiTietPhieuMuon = @MaChiTiet";

                        using (SqlCommand command = new SqlCommand(
                            insertHistory, connection, transaction))
                        {
                            command.Parameters.Add("@SoLuongTra", SqlDbType.Int)
                                .Value = returnQuantity;

                            command.Parameters.Add("@MaChiTiet", SqlDbType.Int)
                                .Value = borrowDetailID;

                            if (command.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    "Không thể ghi lịch sử trả sách.");
                        }

                        // Cập nhật số lượng đã trả
                        int newReturnedQuantity =
                            returnedQuantity + returnQuantity;

                        string updateDetail = @"
                            UPDATE ChiTietPhieuMuon
                            SET SoLuongDaTra = @SoLuongDaTra,
                                TrangThai = CASE
                                    WHEN @SoLuongDaTra >= SoLuong
                                    THEN N'Đã trả'
                                    ELSE N'Đang mượn'
                                END
                            WHERE MaChiTietPhieuMuon = @MaChiTiet";

                        using (SqlCommand command = new SqlCommand(
                            updateDetail, connection, transaction))
                        {
                            command.Parameters.Add("@SoLuongDaTra", SqlDbType.Int)
                                .Value = newReturnedQuantity;

                            command.Parameters.Add("@MaChiTiet", SqlDbType.Int)
                                .Value = borrowDetailID;

                            if (command.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    "Không thể cập nhật chi tiết phiếu mượn.");
                        }

                        // Cộng lại số lượng sách trong kho
                        string updateBook = @"
                            UPDATE Sach
                            SET SoLuongCon = SoLuongCon + @SoLuong
                            WHERE MaSach = @MaSach";

                        using (SqlCommand command = new SqlCommand(
                            updateBook, connection, transaction))
                        {
                            command.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = returnQuantity;

                            command.Parameters.Add("@MaSach", SqlDbType.Int)
                                .Value = bookID;

                            if (command.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    "Không thể cập nhật số lượng sách trong kho.");
                        }

                        // Cập nhật trạng thái phiếu mượn
                        string updateBorrow = @"
                            UPDATE PhieuMuon
                            SET TrangThai = CASE
                                WHEN NOT EXISTS (
                                    SELECT 1
                                    FROM ChiTietPhieuMuon
                                    WHERE MaPhieuMuon = @MaPhieuMuon
                                      AND SoLuongDaTra < SoLuong
                                )
                                THEN N'Đã trả'
                                WHEN HanTra < CAST(GETDATE() AS DATE)
                                THEN N'Quá hạn'
                                ELSE N'Đang mượn'
                            END
                            WHERE MaPhieuMuon = @MaPhieuMuon";

                        using (SqlCommand command = new SqlCommand(
                            updateBorrow, connection, transaction))
                        {
                            command.Parameters.Add("@MaPhieuMuon", SqlDbType.Int)
                                .Value = borrowID;

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // 5. Hủy phiếu mượn khi chưa trả bất kỳ cuốn nào
        public bool CancelBorrow(int borrowID)
        {
            if (borrowID <= 0)
                throw new ArgumentException(
                    "Mã phiếu mượn không hợp lệ.");

            using (SqlConnection connection = CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Kiểm tra phiếu mượn
                        string checkBorrow = @"
                            SELECT COUNT(1)
                            FROM PhieuMuon
                            WHERE MaPhieuMuon = @MaPhieuMuon
                              AND TrangThai IN (N'Đang mượn', N'Quá hạn')";

                        using (SqlCommand command = new SqlCommand(
                            checkBorrow, connection, transaction))
                        {
                            command.Parameters.Add("@MaPhieuMuon", SqlDbType.Int)
                                .Value = borrowID;

                            if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                                throw new Exception(
                                    "Phiếu mượn không tồn tại hoặc không thể hủy.");
                        }

                        // Không cho hủy nếu đã trả một phần hoặc toàn bộ
                        string checkReturned = @"
                            SELECT COUNT(1)
                            FROM ChiTietPhieuMuon
                            WHERE MaPhieuMuon = @MaPhieuMuon
                              AND SoLuongDaTra > 0";

                        using (SqlCommand command = new SqlCommand(
                            checkReturned, connection, transaction))
                        {
                            command.Parameters.Add("@MaPhieuMuon", SqlDbType.Int)
                                .Value = borrowID;

                            if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                                throw new Exception(
                                    "Không thể hủy phiếu vì đã có sách được trả.");
                        }

                        // Hoàn lại số lượng sách trong kho
                        string restoreBooks = @"
                            UPDATE Sach
                            SET SoLuongCon = SoLuongCon + ct.SoLuong
                            FROM Sach s
                            INNER JOIN ChiTietPhieuMuon ct
                                ON s.MaSach = ct.MaSach
                            WHERE ct.MaPhieuMuon = @MaPhieuMuon";

                        using (SqlCommand command = new SqlCommand(
                            restoreBooks, connection, transaction))
                        {
                            command.Parameters.Add("@MaPhieuMuon", SqlDbType.Int)
                                .Value = borrowID;

                            command.ExecuteNonQuery();
                        }

                        // Cập nhật trạng thái chi tiết
                        string updateDetails = @"
                            UPDATE ChiTietPhieuMuon
                            SET TrangThai = N'Đã hủy'
                            WHERE MaPhieuMuon = @MaPhieuMuon";

                        using (SqlCommand command = new SqlCommand(
                            updateDetails, connection, transaction))
                        {
                            command.Parameters.Add("@MaPhieuMuon", SqlDbType.Int)
                                .Value = borrowID;

                            command.ExecuteNonQuery();
                        }

                        // Cập nhật trạng thái phiếu
                        string updateBorrow = @"
                            UPDATE PhieuMuon
                            SET TrangThai = N'Đã hủy'
                            WHERE MaPhieuMuon = @MaPhieuMuon";

                        using (SqlCommand command = new SqlCommand(
                            updateBorrow, connection, transaction))
                        {
                            command.Parameters.Add("@MaPhieuMuon", SqlDbType.Int)
                                .Value = borrowID;

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // 6. Chuyển DataRow thành Borrow
        private Borrow MapBorrow(DataRow row)
        {
            return new Borrow
            {
                BorrowID = Convert.ToInt32(row["MaPhieuMuon"]),
                ReaderID = Convert.ToInt32(row["MaDocGia"]),
                AccountID = Convert.ToInt32(row["MaTaiKhoan"]),
                BorrowDate = Convert.ToDateTime(row["NgayMuon"]),
                DueDate = Convert.ToDateTime(row["HanTra"]),
                Status = Convert.ToString(row["TrangThai"]) ?? ""
            };
        }

        // 7. Chuyển DataRow thành BorrowDetail
        private BorrowDetail MapBorrowDetail(DataRow row)
        {
            return new BorrowDetail
            {
                BorrowDetailID =
                    Convert.ToInt32(row["MaChiTietPhieuMuon"]),
                BorrowID = Convert.ToInt32(row["MaPhieuMuon"]),
                BookID = Convert.ToInt32(row["MaSach"]),
                Quantity = Convert.ToInt32(row["SoLuong"]),
                ReturnedQuantity = Convert.ToInt32(row["SoLuongDaTra"]),
                Status = Convert.ToString(row["TrangThai"]) ?? ""
            };
        }
    }
}