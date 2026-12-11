using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.DAL.Repositories
{
    public class ReturnHistoryRepository : BaseDAL
    {
        public List<ReturnHistory> GetByBorrowID(int borrowID)
        {
            string query = @"
                SELECT
                    ls.MaLichSu,
                    pm.MaPhieuMuon,
                    dg.HoTen,
                    s.TenSach,
                    ls.SoLuongTra,
                    ls.NgayTra,
                    ls.SoNgayQuaHan
                FROM LichSuTraSach ls
                INNER JOIN ChiTietPhieuMuon ct
                    ON ls.MaChiTietPhieuMuon =
                       ct.MaChiTietPhieuMuon
                INNER JOIN PhieuMuon pm
                    ON ct.MaPhieuMuon = pm.MaPhieuMuon
                INNER JOIN DocGia dg
                    ON pm.MaDocGia = dg.MaDocGia
                INNER JOIN Sach s
                    ON ct.MaSach = s.MaSach
                WHERE pm.MaPhieuMuon = @MaPhieuMuon
                ORDER BY ls.NgayTra DESC, ls.MaLichSu DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhieuMuon", SqlDbType.Int)
                {
                    Value = borrowID
                }
            };

            DataTable table = ExecuteQuery(query, parameters);

            List<ReturnHistory> histories = new();

            foreach (DataRow row in table.Rows)
            {
                histories.Add(new ReturnHistory
                {
                    HistoryID = Convert.ToInt32(row["MaLichSu"]),
                    BorrowID = Convert.ToInt32(row["MaPhieuMuon"]),
                    ReaderName = Convert.ToString(row["HoTen"]) ?? "",
                    BookTitle = Convert.ToString(row["TenSach"]) ?? "",
                    ReturnQuantity = Convert.ToInt32(row["SoLuongTra"]),
                    ReturnDate = Convert.ToDateTime(row["NgayTra"]),
                    OverdueDays = Convert.ToInt32(row["SoNgayQuaHan"])
                });
            }

            return histories;
        }
    }
}