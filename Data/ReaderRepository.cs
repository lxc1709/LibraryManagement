using System;
using System.Data;
using System.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    public class ReaderRepository
    {
        public DataTable GetAll(string keyword = "")
        {
            const string sql = "SELECT ReaderId,ReaderCode,FullName,DateOfBirth,Phone,Email,Address FROM Readers WHERE ReaderCode LIKE @k OR FullName LIKE @k OR Phone LIKE @k ORDER BY ReaderId DESC";
            using (var cn = Db.CreateConnection())
            using (var da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");
                var dt = new DataTable(); da.Fill(dt); return dt;
            }
        }

        public void Add(Reader r) => Execute(@"INSERT INTO Readers(ReaderCode,FullName,DateOfBirth,Phone,Email,Address) VALUES(@code,@name,@dob,@phone,@email,@address)", r, false);
        public void Update(Reader r) => Execute(@"UPDATE Readers SET ReaderCode=@code,FullName=@name,DateOfBirth=@dob,Phone=@phone,Email=@email,Address=@address WHERE ReaderId=@id", r, true);
        public void Delete(int id)
        {
            using (var cn=Db.CreateConnection()) using(var cmd=new SqlCommand("DELETE FROM Readers WHERE ReaderId=@id",cn))
            { cmd.Parameters.AddWithValue("@id",id); cn.Open(); cmd.ExecuteNonQuery(); }
        }

        private static void Execute(string sql, Reader r, bool includeId)
        {
            using (var cn=Db.CreateConnection()) using(var cmd=new SqlCommand(sql,cn))
            {
                cmd.Parameters.AddWithValue("@code",r.ReaderCode); cmd.Parameters.AddWithValue("@name",r.FullName);
                cmd.Parameters.AddWithValue("@dob",(object)r.DateOfBirth ?? DBNull.Value); cmd.Parameters.AddWithValue("@phone",(object)r.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email",(object)r.Email ?? DBNull.Value); cmd.Parameters.AddWithValue("@address",(object)r.Address ?? DBNull.Value);
                if(includeId) cmd.Parameters.AddWithValue("@id",r.ReaderId); cn.Open(); cmd.ExecuteNonQuery();
            }
        }
    }
}
