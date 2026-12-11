using System.Data;
using Microsoft.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.DAL;

public class AuthorDAL : BaseDAL
{
    public DataTable GetAll(string keyword = "")
    {
        const string sql = @"
SELECT MaTacGia AS AuthorID,
       TenTacGia AS AuthorName,
       MoTa AS Description,
       DangHoatDong AS IsActive
FROM TacGia
WHERE @keyword = N'' OR TenTacGia LIKE @pattern OR MoTa LIKE @pattern
ORDER BY DangHoatDong DESC, TenTacGia;";

        return ExecuteQuery(sql, new[]
        {
            new SqlParameter("@keyword", SqlDbType.NVarChar, 500) { Value = keyword },
            new SqlParameter("@pattern", SqlDbType.NVarChar, 502) { Value = $"%{keyword}%" }
        });
    }

    public void Add(Author author)
    {
        const string sql = @"
INSERT INTO TacGia (TenTacGia, MoTa, DangHoatDong)
VALUES (@name, @description, 1);";

        ExecuteNonQuery(sql, Parameters(author));
    }

    public void Update(Author author)
    {
        const string sql = @"
UPDATE TacGia
SET TenTacGia = @name,
    MoTa = @description
WHERE MaTacGia = @id;";

        int affected = ExecuteNonQuery(sql, Parameters(author, includeId: true));

        if (affected == 0)
            throw new InvalidOperationException("Không tìm thấy tác giả đã chọn.");
    }

    public void Delete(int authorId)
    {
        const string sql = @"
IF NOT EXISTS (SELECT 1 FROM TacGia WHERE MaTacGia = @id)
    THROW 50002, N'Không tìm thấy tác giả đã chọn.', 1;

IF EXISTS (SELECT 1 FROM Sach WHERE MaTacGia = @id)
    THROW 50001, N'Không thể xóa tác giả vì đang được sử dụng trong danh sách sách. Hãy ngừng hoạt động thay vì xóa.', 1;

DELETE FROM TacGia WHERE MaTacGia = @id;";

        try
        {
            ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@id", SqlDbType.Int) { Value = authorId }
            });
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException(
                "Không thể xóa tác giả vì dữ liệu đang được bảng khác sử dụng. Hãy ngừng hoạt động thay vì xóa.", ex);
        }
        catch (SqlException ex) when (ex.Number == 50001 || ex.Number == 50002)
        {
            throw new InvalidOperationException(ex.Message, ex);
        }
    }

    public void SetActive(int authorId, bool isActive)
    {
        const string sql = "UPDATE TacGia SET DangHoatDong = @active WHERE MaTacGia = @id;";

        int affected = ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@active", SqlDbType.Bit) { Value = isActive },
            new SqlParameter("@id", SqlDbType.Int) { Value = authorId }
        });

        if (affected == 0)
            throw new InvalidOperationException("Không tìm thấy tác giả đã chọn.");
    }

    private static SqlParameter[] Parameters(Author author, bool includeId = false)
    {
        var parameters = new List<SqlParameter>
        {
            new("@name", SqlDbType.NVarChar, 100) { Value = author.AuthorName },
            new("@description", SqlDbType.NVarChar, 500)
            {
                Value = (object?)author.Description ?? DBNull.Value
            }
        };

        if (includeId)
            parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = author.AuthorID });

        return parameters.ToArray();
    }
}