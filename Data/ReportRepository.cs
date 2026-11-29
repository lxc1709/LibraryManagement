using System.Data;
using System.Data.SqlClient;

namespace LibraryManagement.Data
{
    public class ReportRepository
    {
        public DataTable Books() => Load(@"SELECT b.BookCode,b.Title,a.AuthorName,c.CategoryName,b.Quantity,b.AvailableQuantity FROM Books b JOIN Authors a ON b.AuthorId=a.AuthorId JOIN Categories c ON b.CategoryId=c.CategoryId ORDER BY b.Title");
        public DataTable Borrowing() => Load(@"SELECT bs.BorrowCode,r.ReaderCode,r.FullName,b.Title,bs.BorrowDate,bs.DueDate,bd.Quantity-bd.ReturnedQuantity Remaining FROM BorrowSlips bs JOIN Readers r ON bs.ReaderId=r.ReaderId JOIN BorrowDetails bd ON bs.BorrowId=bd.BorrowId JOIN Books b ON bd.BookId=b.BookId WHERE bd.ReturnedQuantity<bd.Quantity ORDER BY bs.DueDate");
        public DataTable Overdue() => Load(@"SELECT bs.BorrowCode,r.FullName,b.Title,bs.DueDate,DATEDIFF(day,bs.DueDate,GETDATE()) DaysLate FROM BorrowSlips bs JOIN Readers r ON bs.ReaderId=r.ReaderId JOIN BorrowDetails bd ON bs.BorrowId=bd.BorrowId JOIN Books b ON bd.BookId=b.BookId WHERE bd.ReturnedQuantity<bd.Quantity AND bs.DueDate<CAST(GETDATE() AS date) ORDER BY DaysLate DESC");
        public int Scalar(string sql){using(var cn=Db.CreateConnection())using(var cmd=new SqlCommand(sql,cn)){cn.Open();return System.Convert.ToInt32(cmd.ExecuteScalar());}}
        private DataTable Load(string sql){using(var cn=Db.CreateConnection())using(var da=new SqlDataAdapter(sql,cn)){var dt=new DataTable();da.Fill(dt);return dt;}}
    }
}
