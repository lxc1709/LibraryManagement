using System.Data;
using System.Data.SqlClient;

namespace LibraryManagement.Data
{
    public class SimpleRepository
    {
        public DataTable GetAuthors() => Get("SELECT AuthorId,AuthorName FROM Authors ORDER BY AuthorId DESC");
        public DataTable GetCategories() => Get("SELECT CategoryId,CategoryName FROM Categories ORDER BY CategoryId DESC");
        public void AddAuthor(string name) => Exec("INSERT INTO Authors(AuthorName) VALUES(@name)",0,name);
        public void UpdateAuthor(int id,string name) => Exec("UPDATE Authors SET AuthorName=@name WHERE AuthorId=@id",id,name);
        public void DeleteAuthor(int id) => Exec("DELETE FROM Authors WHERE AuthorId=@id",id,null);
        public void AddCategory(string name) => Exec("INSERT INTO Categories(CategoryName) VALUES(@name)",0,name);
        public void UpdateCategory(int id,string name) => Exec("UPDATE Categories SET CategoryName=@name WHERE CategoryId=@id",id,name);
        public void DeleteCategory(int id) => Exec("DELETE FROM Categories WHERE CategoryId=@id",id,null);

        private DataTable Get(string sql)
        { using(var cn=Db.CreateConnection()) using(var da=new SqlDataAdapter(sql,cn)){var dt=new DataTable();da.Fill(dt);return dt;} }
        private void Exec(string sql,int id,string name)
        { using(var cn=Db.CreateConnection()) using(var cmd=new SqlCommand(sql,cn)){if(id>0)cmd.Parameters.AddWithValue("@id",id);if(name!=null)cmd.Parameters.AddWithValue("@name",name);cn.Open();cmd.ExecuteNonQuery();} }
    }
}
