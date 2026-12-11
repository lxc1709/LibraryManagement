using System.Data;
using LibraryManagement.Models;
using Microsoft.Data.SqlClient;

namespace LibraryManagement.DAL;

public class PublisherDAL : BaseDAL
{
    public DataTable GetAll(string keyword = "")
    {
        const string sql = @"
SELECT MaNhaXuatBan AS PublisherID,
       TenNhaXuatBan AS PublisherName,
       DiaChi AS Address,
       SoDienThoai AS Phone,
       DangHoatDong AS IsActive
FROM NhaXuatBan
WHERE @keyword = N''
   OR TenNhaXuatBan LIKE @pattern
   OR DiaChi LIKE @pattern
   OR SoDienThoai LIKE @pattern
ORDER BY DangHoatDong DESC, TenNhaXuatBan;";

        return ExecuteQuery(sql, new[]
        {
            new SqlParameter("@keyword", SqlDbType.NVarChar, 500)
            {
                Value = keyword
            },
            new SqlParameter("@pattern", SqlDbType.NVarChar, 502)
            {
                Value = $"%{keyword}%"
            }
        });
    }

    public void Add(Publisher publisher)
    {
        const string sql = @"
INSERT INTO NhaXuatBan
    (TenNhaXuatBan, DiaChi, SoDienThoai, DangHoatDong)
VALUES
    (@name, @address, @phone, 1);";

        ExecuteNonQuery(sql, Parameters(publisher));
    }

    public void Update(Publisher publisher)
    {
        const string sql = @"
UPDATE NhaXuatBan
SET TenNhaXuatBan = @name,
    DiaChi = @address,
    SoDienThoai = @phone
WHERE MaNhaXuatBan = @id;";

        int affected = ExecuteNonQuery(
            sql,
            Parameters(publisher, includeId: true));

        if (affected == 0)
            throw new InvalidOperationException(
                "Không tìm thấy nhà xuất bản đã chọn.");
    }

    public void Delete(int publisherId)
    {
        const string sql = @"
IF NOT EXISTS (
    SELECT 1
    FROM NhaXuatBan
    WHERE MaNhaXuatBan = @id
)
    THROW 50002, N'Không tìm thấy nhà xuất bản đã chọn.', 1;

IF EXISTS (
    SELECT 1
    FROM Sach
    WHERE MaNhaXuatBan = @id
)
    THROW 50001, N'Không thể xóa nhà xuất bản vì đang được sử dụng trong danh sách sách. Hãy ngừng hoạt động thay vì xóa.', 1;

DELETE FROM NhaXuatBan
WHERE MaNhaXuatBan = @id;";

        try
        {
            ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@id", SqlDbType.Int)
                {
                    Value = publisherId
                }
            });
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException(
                "Không thể xóa nhà xuất bản vì dữ liệu đang được bảng khác sử dụng. Hãy ngừng hoạt động thay vì xóa.",
                ex);
        }
        catch (SqlException ex) when (
            ex.Number == 50001 || ex.Number == 50002)
        {
            throw new InvalidOperationException(ex.Message, ex);
        }
    }

    public void SetActive(int publisherId, bool isActive)
    {
        const string sql = @"
UPDATE NhaXuatBan
SET DangHoatDong = @active
WHERE MaNhaXuatBan = @id;";

        int affected = ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@active", SqlDbType.Bit)
            {
                Value = isActive
            },
            new SqlParameter("@id", SqlDbType.Int)
            {
                Value = publisherId
            }
        });

        if (affected == 0)
            throw new InvalidOperationException(
                "Không tìm thấy nhà xuất bản đã chọn.");
    }

    private static SqlParameter[] Parameters(
        Publisher publisher,
        bool includeId = false)
    {
        var parameters = new List<SqlParameter>
        {
            new("@name", SqlDbType.NVarChar, 150)
            {
                Value = publisher.PublisherName
            },
            new("@address", SqlDbType.NVarChar, 250)
            {
                Value = (object?)publisher.Address ?? DBNull.Value
            },
            new("@phone", SqlDbType.VarChar, 20)
            {
                Value = (object?)publisher.Phone ?? DBNull.Value
            }
        };

        if (includeId)
        {
            parameters.Add(new SqlParameter("@id", SqlDbType.Int)
            {
                Value = publisher.PublisherID
            });
        }

        return parameters.ToArray();
    }
}