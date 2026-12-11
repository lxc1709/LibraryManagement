using System.Data;
using Microsoft.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.DAL;

public class BookDAL : BaseDAL
{
    public DataTable GetAll(string keyword = "")
    {
        const string sql = @"
SELECT s.MaSach AS BookID,
       s.TenSach AS BookName,
       s.MaTacGia AS AuthorID,
       tg.TenTacGia AS AuthorName,
       s.MaTheLoai AS CategoryID,
       tl.TenTheLoai AS CategoryName,
       s.MaNhaXuatBan AS PublisherID,
       nxb.TenNhaXuatBan AS PublisherName,
       s.NamXuatBan AS PublishYear,
       s.GiaTien AS Price,
       s.TongSoLuong AS TotalQuantity,
       s.SoLuongCon AS AvailableQuantity,
       s.DangHoatDong AS IsActive
FROM Sach AS s
JOIN TacGia AS tg ON tg.MaTacGia = s.MaTacGia
JOIN TheLoai AS tl ON tl.MaTheLoai = s.MaTheLoai
JOIN NhaXuatBan AS nxb ON nxb.MaNhaXuatBan = s.MaNhaXuatBan
WHERE @keyword = N''
   OR s.TenSach LIKE @pattern
   OR tg.TenTacGia LIKE @pattern
   OR tl.TenTheLoai LIKE @pattern
   OR nxb.TenNhaXuatBan LIKE @pattern
ORDER BY s.DangHoatDong DESC, s.MaSach DESC;";

        return ExecuteQuery(sql, new[]
        {
            new SqlParameter("@keyword", SqlDbType.NVarChar, 200)
            {
                Value = keyword
            },

            new SqlParameter("@pattern", SqlDbType.NVarChar, 202)
            {
                Value = $"%{keyword}%"
            }
        });
    }

    public void Add(Book book)
    {
        const string sql = @"
INSERT INTO Sach
    (TenSach, MaTacGia, MaTheLoai, MaNhaXuatBan,
     NamXuatBan, GiaTien, TongSoLuong, SoLuongCon, DangHoatDong)
VALUES
    (@name, @authorId, @categoryId, @publisherId,
     @year, @price, @quantity, @quantity, 1);";

        ExecuteNonQuery(sql, Parameters(book));
    }

    public void Update(Book book)
    {
        const string sql = @"
UPDATE Sach
SET TenSach = @name,
    MaTacGia = @authorId,
    MaTheLoai = @categoryId,
    MaNhaXuatBan = @publisherId,
    NamXuatBan = @year,
    GiaTien = @price,
    SoLuongCon = SoLuongCon + (@quantity - TongSoLuong),
    TongSoLuong = @quantity
WHERE MaSach = @id
  AND SoLuongCon + (@quantity - TongSoLuong) >= 0;";

        int affected = ExecuteNonQuery(
            sql,
            Parameters(book, includeId: true));

        if (affected == 0)
        {
            throw new InvalidOperationException(
                "Không thể cập nhật: tổng số lượng mới thấp hơn số sách đang được mượn hoặc sách không còn tồn tại.");
        }
    }

    public void SetActive(int bookId, bool isActive)
    {
        const string sql = @"
UPDATE Sach
SET DangHoatDong = @active
WHERE MaSach = @id;";

        int affected = ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@active", SqlDbType.Bit)
            {
                Value = isActive
            },

            new SqlParameter("@id", SqlDbType.Int)
            {
                Value = bookId
            }
        });

        if (affected == 0)
            throw new InvalidOperationException(
                "Không tìm thấy sách đã chọn.");
    }

    // Xóa vĩnh viễn sách nếu chưa từng xuất hiện trong lịch sử mượn.
    public void Delete(int bookId)
    {
        const string sql = @"
IF NOT EXISTS (
    SELECT 1
    FROM Sach
    WHERE MaSach = @id
)
    THROW 50002, N'Không tìm thấy sách đã chọn.', 1;

IF EXISTS (
    SELECT 1
    FROM ChiTietPhieuMuon
    WHERE MaSach = @id
)
    THROW 50001,
    N'Không thể xóa sách vì sách đã phát sinh lịch sử mượn. Hãy giữ lại dữ liệu để bảo toàn lịch sử giao dịch.',
    1;

DELETE FROM Sach
WHERE MaSach = @id;";

        ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@id", SqlDbType.Int)
            {
                Value = bookId
            }
        });
    }

    private static SqlParameter[] Parameters(
        Book book,
        bool includeId = false)
    {
        var parameters = new List<SqlParameter>
        {
            new("@name", SqlDbType.NVarChar, 200)
            {
                Value = book.BookName
            },

            new("@authorId", SqlDbType.Int)
            {
                Value = book.AuthorID
            },

            new("@categoryId", SqlDbType.Int)
            {
                Value = book.CategoryID
            },

            new("@publisherId", SqlDbType.Int)
            {
                Value = book.PublisherID
            },

            new("@year", SqlDbType.Int)
            {
                Value = (object?)book.PublishYear ?? DBNull.Value
            },

            new SqlParameter("@price", SqlDbType.Decimal)
            {
                Precision = 12,
                Scale = 2,
                Value = book.Price
            },

            new("@quantity", SqlDbType.Int)
            {
                Value = book.TotalQuantity
            }
        };

        if (includeId)
        {
            parameters.Add(
                new SqlParameter("@id", SqlDbType.Int)
                {
                    Value = book.BookID
                });
        }

        return parameters.ToArray();
    }
}