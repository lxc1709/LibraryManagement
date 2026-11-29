using System;
using System.Data;
using System.Data.SqlClient;

namespace LibraryManagement.Data
{
    public class BorrowRepository
    {
        public string CreateBorrow(int readerId, DateTime borrowDate, DateTime dueDate, int bookId, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Số lượng mượn phải lớn hơn 0.");
            using (var cn = Db.CreateConnection())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        int available;
                        using (var check = new SqlCommand("SELECT AvailableQuantity FROM Books WITH (UPDLOCK,ROWLOCK) WHERE BookId=@id", cn, tx))
                        { check.Parameters.AddWithValue("@id", bookId); available = Convert.ToInt32(check.ExecuteScalar()); }
                        if (available < quantity) throw new InvalidOperationException("Số lượng sách còn lại không đủ.");

                        string code = "PM" + DateTime.Now.ToString("yyyyMMddHHmmss");
                        int borrowId;
                        using (var cmd = new SqlCommand(@"INSERT INTO BorrowSlips(BorrowCode,ReaderId,BorrowDate,DueDate,Status)
VALUES(@code,@reader,@borrow,@due,N'Đang mượn'); SELECT CAST(SCOPE_IDENTITY() AS int);", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@code", code); cmd.Parameters.AddWithValue("@reader", readerId);
                            cmd.Parameters.AddWithValue("@borrow", borrowDate.Date); cmd.Parameters.AddWithValue("@due", dueDate.Date);
                            borrowId = (int)cmd.ExecuteScalar();
                        }
                        using (var cmd = new SqlCommand("INSERT INTO BorrowDetails(BorrowId,BookId,Quantity,ReturnedQuantity) VALUES(@borrow,@book,@qty,0)", cn, tx))
                        { cmd.Parameters.AddWithValue("@borrow",borrowId);cmd.Parameters.AddWithValue("@book",bookId);cmd.Parameters.AddWithValue("@qty",quantity);cmd.ExecuteNonQuery(); }
                        using (var cmd = new SqlCommand("UPDATE Books SET AvailableQuantity=AvailableQuantity-@qty WHERE BookId=@book", cn, tx))
                        { cmd.Parameters.AddWithValue("@qty",quantity);cmd.Parameters.AddWithValue("@book",bookId);cmd.ExecuteNonQuery(); }
                        tx.Commit(); return code;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public DataTable ActiveBorrows(string keyword="")
        {
            const string sql=@"SELECT bs.BorrowId,bs.BorrowCode,r.ReaderCode,r.FullName,b.Title,bd.BookId,bd.Quantity,bd.ReturnedQuantity,
(bs.DueDate),DATEDIFF(day,bs.DueDate,GETDATE()) DaysLate
FROM BorrowSlips bs JOIN Readers r ON bs.ReaderId=r.ReaderId JOIN BorrowDetails bd ON bs.BorrowId=bd.BorrowId JOIN Books b ON bd.BookId=b.BookId
WHERE bd.ReturnedQuantity < bd.Quantity AND (bs.BorrowCode LIKE @k OR r.FullName LIKE @k OR b.Title LIKE @k) ORDER BY bs.DueDate";
            using(var cn=Db.CreateConnection()) using(var da=new SqlDataAdapter(sql,cn)){da.SelectCommand.Parameters.AddWithValue("@k","%"+keyword+"%");var dt=new DataTable();da.Fill(dt);return dt;}
        }

        public void ReturnBook(int borrowId,int bookId,int quantity)
        {
            if(quantity<=0) throw new ArgumentException("Số lượng trả phải lớn hơn 0.");
            using(var cn=Db.CreateConnection())
            { cn.Open(); using(var tx=cn.BeginTransaction()) { try {
                int remain;
                using(var cmd=new SqlCommand("SELECT Quantity-ReturnedQuantity FROM BorrowDetails WITH(UPDLOCK) WHERE BorrowId=@borrow AND BookId=@book",cn,tx))
                {cmd.Parameters.AddWithValue("@borrow",borrowId);cmd.Parameters.AddWithValue("@book",bookId);var x=cmd.ExecuteScalar();if(x==null)throw new InvalidOperationException("Không tìm thấy chi tiết mượn.");remain=Convert.ToInt32(x);}
                if(quantity>remain) throw new InvalidOperationException("Số lượng trả vượt quá số lượng còn phải trả.");
                using(var cmd=new SqlCommand("UPDATE BorrowDetails SET ReturnedQuantity=ReturnedQuantity+@qty, ReturnDate=GETDATE() WHERE BorrowId=@borrow AND BookId=@book",cn,tx))
                {cmd.Parameters.AddWithValue("@qty",quantity);cmd.Parameters.AddWithValue("@borrow",borrowId);cmd.Parameters.AddWithValue("@book",bookId);cmd.ExecuteNonQuery();}
                using(var cmd=new SqlCommand("UPDATE Books SET AvailableQuantity=AvailableQuantity+@qty WHERE BookId=@book",cn,tx))
                {cmd.Parameters.AddWithValue("@qty",quantity);cmd.Parameters.AddWithValue("@book",bookId);cmd.ExecuteNonQuery();}
                using(var cmd=new SqlCommand(@"UPDATE BorrowSlips SET Status=CASE WHEN EXISTS(SELECT 1 FROM BorrowDetails WHERE BorrowId=@borrow AND ReturnedQuantity<Quantity) THEN N'Đang mượn' ELSE N'Đã trả' END WHERE BorrowId=@borrow",cn,tx))
                {cmd.Parameters.AddWithValue("@borrow",borrowId);cmd.ExecuteNonQuery();}
                tx.Commit();
            } catch {tx.Rollback();throw;} } }
        }
    }
}
