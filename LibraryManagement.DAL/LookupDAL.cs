using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagement.DAL;

public class LookupDAL : BaseDAL
{
    public DataTable GetAuthors(int includeId = 0)
    {
        const string sql = @"
SELECT MaTacGia AS AuthorID,
       TenTacGia + CASE WHEN DangHoatDong = 1 THEN N'' ELSE N' (ngừng hoạt động)' END AS DisplayName
FROM TacGia
WHERE DangHoatDong = 1 OR MaTacGia = @includeId
ORDER BY TenTacGia;";
        return Load(sql, includeId);
    }

    public DataTable GetCategories(int includeId = 0)
    {
        const string sql = @"
SELECT MaTheLoai AS CategoryID,
       TenTheLoai + CASE WHEN DangHoatDong = 1 THEN N'' ELSE N' (ngừng hoạt động)' END AS DisplayName
FROM TheLoai
WHERE DangHoatDong = 1 OR MaTheLoai = @includeId
ORDER BY TenTheLoai;";
        return Load(sql, includeId);
    }

    public DataTable GetPublishers(int includeId = 0)
    {
        const string sql = @"
SELECT MaNhaXuatBan AS PublisherID,
       TenNhaXuatBan + CASE WHEN DangHoatDong = 1 THEN N'' ELSE N' (ngừng hoạt động)' END AS DisplayName
FROM NhaXuatBan
WHERE DangHoatDong = 1 OR MaNhaXuatBan = @includeId
ORDER BY TenNhaXuatBan;";
        return Load(sql, includeId);
    }

    private DataTable Load(string sql, int includeId)
    {
        return ExecuteQuery(sql, new[]
        {
            new SqlParameter("@includeId", SqlDbType.Int) { Value = includeId }
        });
    }
}
