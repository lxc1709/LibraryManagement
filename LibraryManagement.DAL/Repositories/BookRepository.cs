
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.DAL.Repositories
{
    public class BookRepository : BaseDAL
    {
        // 1. Lấy danh sách sách
        public List<Book> GetAll()
        {
            string query = @"
                SELECT MaSach, TenSach, MaTacGia, MaTheLoai,
                       MaNhaXuatBan, NamXuatBan, GiaTien,
                       TongSoLuong, SoLuongCon
                FROM Sach
                WHERE DangHoatDong = 1
                ORDER BY MaSach DESC";

            DataTable table = ExecuteQuery(query);
            List<Book> books = new List<Book>();

            foreach (DataRow row in table.Rows)
            {
                books.Add(MapBook(row));
            }

            return books;
        }

        // 2. Tìm kiếm sách theo mã hoặc tên
        public List<Book> Search(string keyword)
        {
            string query = @"
                SELECT MaSach, TenSach, MaTacGia, MaTheLoai,
                       MaNhaXuatBan, NamXuatBan, GiaTien,
                       TongSoLuong, SoLuongCon
                FROM Sach
                WHERE DangHoatDong = 1
                  AND (
                      CAST(MaSach AS VARCHAR(20)) LIKE @Keyword
                      OR TenSach LIKE @Keyword
                  )
                ORDER BY MaSach DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Keyword", "%" + (keyword ?? "").Trim() + "%")
            };

            DataTable table = ExecuteQuery(query, parameters);
            List<Book> books = new List<Book>();

            foreach (DataRow row in table.Rows)
            {
                books.Add(MapBook(row));
            }

            return books;
        }

        // 3. Thêm sách
        public int Add(Book book)
        {
            string query = @"
                INSERT INTO Sach
                (
                    TenSach, MaTacGia, MaTheLoai,
                    MaNhaXuatBan, NamXuatBan, GiaTien,
                    TongSoLuong, SoLuongCon, DangHoatDong
                )
                OUTPUT INSERTED.MaSach
                VALUES
                (
                    @TenSach, @MaTacGia, @MaTheLoai,
                    @MaNhaXuatBan, @NamXuatBan, @GiaTien,
                    @TongSoLuong, @SoLuongCon, 1
                )";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TenSach", SqlDbType.NVarChar, 200)
                {
                    Value = book.BookName
                },
                new SqlParameter("@MaTacGia", SqlDbType.Int)
                {
                    Value = book.AuthorID
                },
                new SqlParameter("@MaTheLoai", SqlDbType.Int)
                {
                    Value = book.CategoryID
                },
                new SqlParameter("@MaNhaXuatBan", SqlDbType.Int)
                {
                    Value = book.PublisherID
                },
                new SqlParameter("@NamXuatBan", SqlDbType.Int)
                {
                    Value = (object?)book.PublishYear ?? DBNull.Value
                },
                new SqlParameter("@GiaTien", SqlDbType.Decimal)
                {
                    Precision = 12,
                    Scale = 2,
                    Value = book.Price
                },
                new SqlParameter("@TongSoLuong", SqlDbType.Int)
                {
                    Value = book.TotalQuantity
                },
                new SqlParameter("@SoLuongCon", SqlDbType.Int)
                {
                    Value = book.TotalQuantity
                }
            };

            DataTable result = ExecuteQuery(query, parameters);

            return result.Rows.Count > 0
                ? Convert.ToInt32(result.Rows[0][0])
                : 0;
        }

        // 4. Cập nhật thông tin sách
        public bool Update(Book book)
        {
            string query = @"
                UPDATE Sach
                SET TenSach = @TenSach,
                    MaTacGia = @MaTacGia,
                    MaTheLoai = @MaTheLoai,
                    MaNhaXuatBan = @MaNhaXuatBan,
                    NamXuatBan = @NamXuatBan,
                    GiaTien = @GiaTien,
                    SoLuongCon = SoLuongCon + (@TongSoLuong - TongSoLuong), TongSoLuong = @TongSoLuong
                WHERE MaSach = @MaSach
                  AND DangHoatDong = 1
                  AND @TongSoLuong >=
                      (TongSoLuong - SoLuongCon)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaSach", SqlDbType.Int)
                {
                    Value = book.BookID
                },
                new SqlParameter("@TenSach", SqlDbType.NVarChar, 200)
                {
                    Value = book.BookName
                },
                new SqlParameter("@MaTacGia", SqlDbType.Int)
                {
                    Value = book.AuthorID
                },
                new SqlParameter("@MaTheLoai", SqlDbType.Int)
                {
                    Value = book.CategoryID
                },
                new SqlParameter("@MaNhaXuatBan", SqlDbType.Int)
                {
                    Value = book.PublisherID
                },
                new SqlParameter("@NamXuatBan", SqlDbType.Int)
                {
                    Value = (object?)book.PublishYear ?? DBNull.Value
                },
                new SqlParameter("@GiaTien", SqlDbType.Decimal)
                {
                    Precision = 12,
                    Scale = 2,
                    Value = book.Price
                },
                new SqlParameter("@TongSoLuong", SqlDbType.Int)
                {
                    Value = book.TotalQuantity
                }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }

        // 5. Ngừng hoạt động sách (xóa mềm)
        public bool Deactivate(int bookID)
        {
            string query = @"
                UPDATE Sach
                SET DangHoatDong = 0
                WHERE MaSach = @MaSach
                  AND DangHoatDong = 1
                  AND NOT EXISTS (
                      SELECT 1
                      FROM ChiTietPhieuMuon ct
                      INNER JOIN PhieuMuon pm
                          ON ct.MaPhieuMuon = pm.MaPhieuMuon
                      WHERE ct.MaSach = Sach.MaSach
                        AND ct.SoLuongDaTra < ct.SoLuong
                        AND pm.TrangThai IN (N'Đang mượn', N'Quá hạn')
                  )";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaSach", SqlDbType.Int)
                {
                    Value = bookID
                }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }
        // Lấy danh sách tác giả
        public List<Author> GetAuthors()
        {
            string query = @"
        SELECT MaTacGia, TenTacGia, MoTa
        FROM TacGia
        WHERE DangHoatDong = 1
        ORDER BY TenTacGia";

            DataTable table = ExecuteQuery(query);
            List<Author> authors = new List<Author>();

            foreach (DataRow row in table.Rows)
            {
                authors.Add(new Author
                {
                    AuthorID = Convert.ToInt32(row["MaTacGia"]),
                    AuthorName = Convert.ToString(row["TenTacGia"]) ?? "",
                    Description = row["MoTa"] == DBNull.Value
                        ? null
                        : Convert.ToString(row["MoTa"])
                });
            }

            return authors;
        }

        // Lấy danh sách thể loại
        public List<Category> GetCategories()
        {
            string query = @"
        SELECT MaTheLoai, TenTheLoai, MoTa
        FROM TheLoai
        WHERE DangHoatDong = 1
        ORDER BY TenTheLoai";

            DataTable table = ExecuteQuery(query);
            List<Category> categories = new List<Category>();

            foreach (DataRow row in table.Rows)
            {
                categories.Add(new Category
                {
                    CategoryID = Convert.ToInt32(row["MaTheLoai"]),
                    CategoryName = Convert.ToString(row["TenTheLoai"]) ?? "",
                    Description = row["MoTa"] == DBNull.Value
                        ? null
                        : Convert.ToString(row["MoTa"])
                });
            }

            return categories;
        }

        // Lấy danh sách nhà xuất bản
        public List<Publisher> GetPublishers()
        {
            string query = @"
        SELECT MaNhaXuatBan, TenNhaXuatBan,
               DiaChi, SoDienThoai
        FROM NhaXuatBan
        WHERE DangHoatDong = 1
        ORDER BY TenNhaXuatBan";

            DataTable table = ExecuteQuery(query);
            List<Publisher> publishers = new List<Publisher>();

            foreach (DataRow row in table.Rows)
            {
                publishers.Add(new Publisher
                {
                    PublisherID = Convert.ToInt32(row["MaNhaXuatBan"]),
                    PublisherName = Convert.ToString(row["TenNhaXuatBan"]) ?? "",
                    Address = row["DiaChi"] == DBNull.Value
                        ? null
                        : Convert.ToString(row["DiaChi"]),
                    Phone = row["SoDienThoai"] == DBNull.Value
                        ? null
                        : Convert.ToString(row["SoDienThoai"])
                });
            }

            return publishers;
        }
        // 6. Chuyển DataRow thành Book
        private Book MapBook(DataRow row)
        {
            return new Book
            {
                BookID = Convert.ToInt32(row["MaSach"]),
                BookName = Convert.ToString(row["TenSach"]) ?? "",
                AuthorID = Convert.ToInt32(row["MaTacGia"]),
                CategoryID = Convert.ToInt32(row["MaTheLoai"]),
                PublisherID = Convert.ToInt32(row["MaNhaXuatBan"]),
                PublishYear = row["NamXuatBan"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(row["NamXuatBan"]),
                Price = Convert.ToDecimal(row["GiaTien"]),
                TotalQuantity = Convert.ToInt32(row["TongSoLuong"]),
                AvailableQuantity = Convert.ToInt32(row["SoLuongCon"])
            };
        }
    }
}
