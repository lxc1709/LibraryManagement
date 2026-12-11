using System.Data;
using LibraryManagement.Models;
using Microsoft.Data.SqlClient;

namespace LibraryManagement.DAL;

public class CategoryDAL : BaseDAL
{
    public DataTable GetAll(string keyword = "")
    {
        const string sql = @"
SELECT MaTheLoai AS CategoryID,
       TenTheLoai AS CategoryName,
       MoTa AS Description,
       DangHoatDong AS IsActive
FROM TheLoai
WHERE @keyword = N'' OR TenTheLoai LIKE @pattern OR MoTa LIKE @pattern
ORDER BY DangHoatDong DESC, TenTheLoai;";

        return ExecuteQuery(sql, new[]
        {
            new SqlParameter("@keyword", SqlDbType.NVarChar, 500) { Value = keyword },
            new SqlParameter("@pattern", SqlDbType.NVarChar, 502) { Value = $"%{keyword}%" }
        });
    }

    public void Add(Category category)
    {
        const string sql = @"
INSERT INTO TheLoai (TenTheLoai, MoTa, DangHoatDong)
VALUES (@name, @description, 1);";

        ExecuteUniqueNameOperation(sql, Parameters(category));
    }

    public void Update(Category category)
    {
        const string sql = @"
UPDATE TheLoai
SET TenTheLoai = @name,
    MoTa = @description
WHERE MaTheLoai = @id;";

        int affected = ExecuteUniqueNameOperation(sql, Parameters(category, includeId: true));

        if (affected == 0)
            throw new InvalidOperationException("Không tìm thấy thể loại đã chọn.");
    }

    public void Delete(int categoryId)
    {
        const string sql = @"
IF NOT EXISTS (SELECT 1 FROM TheLoai WHERE MaTheLoai = @id)
    THROW 50002, N'Không tìm thấy thể loại đã chọn.', 1;

IF EXISTS (SELECT 1 FROM Sach WHERE MaTheLoai = @id)
    THROW 50001, N'Không thể xóa thể loại vì đang được sử dụng trong danh sách sách. Hãy ngừng hoạt động thay vì xóa.', 1;

DELETE FROM TheLoai WHERE MaTheLoai = @id;";

        try
        {
            ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@id", SqlDbType.Int) { Value = categoryId }
            });
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException(
                "Không thể xóa thể loại vì dữ liệu đang được bảng khác sử dụng. Hãy ngừng hoạt động thay vì xóa.", ex);
        }
        catch (SqlException ex) when (ex.Number == 50001 || ex.Number == 50002)
        {
            throw new InvalidOperationException(ex.Message, ex);
        }
    }

    public void SetActive(int categoryId, bool isActive)
    {
        const string sql = "UPDATE TheLoai SET DangHoatDong = @active WHERE MaTheLoai = @id;";

        int affected = ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@active", SqlDbType.Bit) { Value = isActive },
            new SqlParameter("@id", SqlDbType.Int) { Value = categoryId }
        });

        if (affected == 0)
            throw new InvalidOperationException("Không tìm thấy thể loại đã chọn.");
    }

    private int ExecuteUniqueNameOperation(string sql, SqlParameter[] parameters)
    {
        try
        {
            return ExecuteNonQuery(sql, parameters);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Tên thể loại đã tồn tại.", ex);
        }
    }

    private static SqlParameter[] Parameters(Category category, bool includeId = false)
    {
        var parameters = new List<SqlParameter>
        {
            new("@name", SqlDbType.NVarChar, 100) { Value = category.CategoryName },
            new("@description", SqlDbType.NVarChar, 500)
            {
                Value = (object?)category.Description ?? DBNull.Value
            }
        };

        if (includeId)
            parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = category.CategoryID });

        return parameters.ToArray();
    }
}