using LibraryManagement.DAL;
using Microsoft.Data.SqlClient;

namespace LibraryManagement.DAL.Repositories
{
    public class OverdueBorrowRepository : BaseDAL
    {
        // Tự động chuyển phiếu đang mượn thành quá hạn
        // nếu đã vượt hạn trả và vẫn còn sách chưa trả.
        public void UpdateOverdueStatuses()
        {
            string query = @"
                UPDATE PhieuMuon
                SET TrangThai = N'Quá hạn'
                WHERE TrangThai = N'Đang mượn'
                  AND HanTra < CAST(GETDATE() AS DATE)
                  AND EXISTS
                  (
                      SELECT 1
                      FROM ChiTietPhieuMuon ct
                      WHERE ct.MaPhieuMuon = PhieuMuon.MaPhieuMuon
                        AND ct.SoLuongDaTra < ct.SoLuong
                  );";

            ExecuteNonQuery(query);
        }

        // Kiểm tra độc giả có sách quá hạn chưa trả hay không.
        public bool HasOverdueBooks(int readerID)
        {
            string query = @"
                SELECT TOP 1 1
                FROM PhieuMuon pm
                INNER JOIN ChiTietPhieuMuon ct
                    ON pm.MaPhieuMuon = ct.MaPhieuMuon
                WHERE pm.MaDocGia = @MaDocGia
                  AND pm.HanTra < CAST(GETDATE() AS DATE)
                  AND pm.TrangThai IN (N'Đang mượn', N'Quá hạn')
                  AND ct.SoLuongDaTra < ct.SoLuong;";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaDocGia", readerID)
            };

            var result = ExecuteQuery(query, parameters);

            return result.Rows.Count > 0;
        }
    }
}