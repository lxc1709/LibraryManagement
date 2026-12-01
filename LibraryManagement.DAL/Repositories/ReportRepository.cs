
using System.Data;

namespace LibraryManagement.DAL.Repositories
{
    public class ReportRepository : BaseDAL
    {
        // 1. Tổng số đầu sách đang hoạt động
        public int GetTotalBooks()
        {
            string query = @"
                SELECT COUNT(*)
                FROM Sach
                WHERE DangHoatDong = 1";

            DataTable table = ExecuteQuery(query);
            return Convert.ToInt32(table.Rows[0][0]);
        }

        // 2. Tổng số lượng sách trong thư viện
        public int GetTotalBookCopies()
        {
            string query = @"
                SELECT ISNULL(SUM(TongSoLuong), 0)
                FROM Sach
                WHERE DangHoatDong = 1";

            DataTable table = ExecuteQuery(query);
            return Convert.ToInt32(table.Rows[0][0]);
        }

        // 3. Tổng số độc giả đang hoạt động
        public int GetTotalReaders()
        {
            string query = @"
                SELECT COUNT(*)
                FROM DocGia
                WHERE DangHoatDong = 1";

            DataTable table = ExecuteQuery(query);
            return Convert.ToInt32(table.Rows[0][0]);
        }

        // 4. Tổng số phiếu đang mượn
        public int GetBorrowingCount()
        {
            string query = @"
                SELECT COUNT(*)
                FROM PhieuMuon
                WHERE TrangThai = N'Đang mượn'";

            DataTable table = ExecuteQuery(query);
            return Convert.ToInt32(table.Rows[0][0]);
        }

        // 5. Tổng số phiếu quá hạn
        public int GetOverdueCount()
        {
            string query = @"
                SELECT COUNT(*)
                FROM PhieuMuon
                WHERE HanTra < CAST(GETDATE() AS DATE)
                  AND TrangThai IN (N'Đang mượn', N'Quá hạn')";

            DataTable table = ExecuteQuery(query);
            return Convert.ToInt32(table.Rows[0][0]);
        }

        // 6. Top 10 sách được mượn nhiều nhất
        public DataTable GetMostBorrowedBooks()
        {
            string query = @"
                SELECT TOP 10
                    s.MaSach,
                    s.TenSach,
                    SUM(ct.SoLuong) AS TongLuotMuon
                FROM ChiTietPhieuMuon ct
                INNER JOIN Sach s
                    ON ct.MaSach = s.MaSach
                INNER JOIN PhieuMuon pm
                    ON ct.MaPhieuMuon = pm.MaPhieuMuon
                WHERE pm.TrangThai <> N'Đã hủy'
                GROUP BY s.MaSach, s.TenSach
                ORDER BY SUM(ct.SoLuong) DESC";

            return ExecuteQuery(query);
        }

        // 7. Thống kê số lượng sách còn lại
        public int GetAvailableBookCopies()
        {
            string query = @"
                SELECT ISNULL(SUM(SoLuongCon), 0)
                FROM Sach
                WHERE DangHoatDong = 1";

            DataTable table = ExecuteQuery(query);
            return Convert.ToInt32(table.Rows[0][0]);
        }
    }
}
