using System;
using System.Windows.Forms;
using LibraryManagement.Data;
using LibraryManagement.Utils;
namespace LibraryManagement.Forms
{
    public class AuthorForm:Form
    {
        private readonly SimpleRepository repo=new SimpleRepository();private readonly DataGridView grid=Ui.Grid();private readonly TextBox name=Ui.TextBox(280);private int id;
        public AuthorForm(){Padding=new Padding(10);var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=55};top.Controls.Add(Ui.Label("Tên tác giả",90));top.Controls.Add(name);var a=Ui.Button("Thêm"),u=Ui.Button("Sửa"),d=Ui.Button("Xóa"),c=Ui.Button("Làm mới");a.Click+=(s,e)=>Act(0);u.Click+=(s,e)=>Act(1);d.Click+=(s,e)=>Act(2);c.Click+=(s,e)=>{id=0;name.Clear();};top.Controls.Add(a);top.Controls.Add(u);top.Controls.Add(d);top.Controls.Add(c);grid.CellClick+=(s,e)=>{if(e.RowIndex>=0){id=Convert.ToInt32(grid.Rows[e.RowIndex].Cells["AuthorId"].Value);name.Text=grid.Rows[e.RowIndex].Cells["AuthorName"].Value.ToString();}};Controls.Add(grid);Controls.Add(top);Load+=(s,e)=>RefreshData();}
        private void Act(int mode){try{if(mode!=2&&string.IsNullOrWhiteSpace(name.Text))throw new Exception("Tên tác giả không được trống.");if(mode==0)repo.AddAuthor(name.Text.Trim());else if(mode==1){if(id==0)throw new Exception("Hãy chọn tác giả.");repo.UpdateAuthor(id,name.Text.Trim());}else{if(id==0)return;repo.DeleteAuthor(id);}id=0;name.Clear();RefreshData();}catch(Exception ex){MessageBox.Show("Không thể thực hiện. Tác giả có thể đang được sách sử dụng.\n"+ex.Message);}}
        private void RefreshData(){grid.DataSource=repo.GetAuthors();}
    }
}
