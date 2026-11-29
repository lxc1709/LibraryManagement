using System.Data;
using System.Data.SqlClient;

namespace LibraryManagement.Data
{
    public class LookupRepository
    {
        public DataTable Authors() => Load("SELECT AuthorId, AuthorName FROM Authors ORDER BY AuthorName");
        public DataTable Categories() => Load("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName");
        public DataTable Readers() => Load("SELECT ReaderId, ReaderCode + ' - ' + FullName DisplayName FROM Readers ORDER BY FullName");
        public DataTable BooksAvailable() => Load("SELECT BookId, BookCode + ' - ' + Title + ' (còn ' + CAST(AvailableQuantity AS varchar(10)) + ')' DisplayName FROM Books WHERE AvailableQuantity > 0 ORDER BY Title");

        private DataTable Load(string sql)
        {
            using (var cn = Db.CreateConnection())
            using (var da = new SqlDataAdapter(sql, cn))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
