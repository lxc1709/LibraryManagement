using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagement.Models;

namespace LibraryManagement.DAL.Repositories
{
    public class OverdueReaderRepository : BaseDAL
    {
        // Lấy danh sách độc giả còn sách quá hạn chưa trả
        public List<OverdueReader> GetOverdueReaders()
        {
            string query = @"
                SELECT
                    dg.MaDocGia,
                    dg.HoTen,
                    dg.SoDienThoai,

                    COUNT(DISTINCT pm.MaPhieuMuon)
                        AS SoPhieuQuaHan,

                    SUM(ct.SoLuong - ct.SoLuongDaTra)
                        AS TongSachChuaTra,

                    MAX(
                        DATEDIFF(
                            DAY,
                            pm.HanTra,
                            CAST(GETDATE() AS DATE)
                        )
                    ) AS SoNgayQuaHanNhieuNhat

                FROM DocGia dg

                INNER JOIN PhieuMuon pm
                    ON dg.MaDocGia = pm.MaDocGia

                INNER JOIN ChiTietPhieuMuon ct
                    ON pm.MaPhieuMuon = ct.MaPhieuMuon

                WHERE pm.HanTra < CAST(GETDATE() AS DATE)

                    AND pm.TrangThai IN
                    (
                        N'Đang mượn',
                        N'Quá hạn'
                    )

                    AND ct.SoLuongDaTra < ct.SoLuong

                GROUP BY
                    dg.MaDocGia,
                    dg.HoTen,
                    dg.SoDienThoai

                ORDER BY
                    SoNgayQuaHanNhieuNhat DESC,
                    dg.MaDocGia DESC";

            DataTable table = ExecuteQuery(query);

            List<OverdueReader> readers = new List<OverdueReader>();

            foreach (DataRow row in table.Rows)
            {
                readers.Add(new OverdueReader
                {
                    ReaderID = Convert.ToInt32(row["MaDocGia"]),

                    FullName = Convert.ToString(row["HoTen"]) ?? "",

                    Phone = row["SoDienThoai"] == DBNull.Value
                        ? null
                        : Convert.ToString(row["SoDienThoai"]),

                    OverdueBorrowCount =
                        Convert.ToInt32(row["SoPhieuQuaHan"]),

                    UnreturnedBookCount =
                        Convert.ToInt32(row["TongSachChuaTra"]),

                    MaxOverdueDays =
                        Convert.ToInt32(row["SoNgayQuaHanNhieuNhat"])
                });
            }

            return readers;
        }
    }
}