using System;
using System.Data;
using System.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    public class BookRepository
    {
        public DataTable GetAll(string keyword = "")
        {
            const string sql = @"SELECT b.BookId,b.BookCode,b.Title,a.AuthorName,c.CategoryName,b.PublishYear,b.Quantity,b.AvailableQuantity
FROM Books b JOIN Authors a ON b.AuthorId=a.AuthorId JOIN Categories c ON b.CategoryId=c.CategoryId
WHERE b.BookCode LIKE @k OR b.Title LIKE @k OR a.AuthorName LIKE @k OR c.CategoryName LIKE @k
ORDER BY b.BookId DESC";
            using (var cn = Db.CreateConnection())
            using (var da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Add(Book b)
        {
            const string sql = @"INSERT INTO Books(BookCode,Title,AuthorId,CategoryId,PublishYear,Quantity,AvailableQuantity)
VALUES(@code,@title,@author,@category,@year,@qty,@qty)";
            Execute(sql,b,false);
        }

        public void Update(Book b)
        {
            const string sql = @"UPDATE Books SET BookCode=@code,Title=@title,AuthorId=@author,CategoryId=@category,
PublishYear=@year, AvailableQuantity = AvailableQuantity + (@qty-Quantity), Quantity=@qty
WHERE BookId=@id AND AvailableQuantity + (@qty-Quantity) >= 0";
            Execute(sql,b,true);
        }

        public void Delete(int id)
        {
            using (var cn = Db.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Books WHERE BookId=@id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void Execute(string sql, Book b, bool includeId)
        {
            using (var cn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@code", b.BookCode);
                cmd.Parameters.AddWithValue("@title", b.Title);
                cmd.Parameters.AddWithValue("@author", b.AuthorId);
                cmd.Parameters.AddWithValue("@category", b.CategoryId);
                cmd.Parameters.AddWithValue("@year", b.PublishYear);
                cmd.Parameters.AddWithValue("@qty", b.Quantity);
                if (includeId) cmd.Parameters.AddWithValue("@id", b.BookId);
                cn.Open();
                if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("Không thể cập nhật: số lượng mới nhỏ hơn số sách đang được mượn.");
            }
        }
    }
}
