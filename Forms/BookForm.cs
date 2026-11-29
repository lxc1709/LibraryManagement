using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Utils;

namespace LibraryManagement.Forms
{
    public class BookForm : Form
    {
        private readonly BookRepository repo=new BookRepository(); private readonly LookupRepository lookup=new LookupRepository();
        private readonly DataGridView grid=Ui.Grid(); private readonly TextBox code=Ui.TextBox(),title=Ui.TextBox(280),year=Ui.TextBox(90),qty=Ui.TextBox(90),search=Ui.TextBox(250);
        private readonly ComboBox author=new ComboBox{Width=200,DropDownStyle=ComboBoxStyle.DropDownList,Margin=new Padding(5)},category=new ComboBox{Width=200,DropDownStyle=ComboBoxStyle.DropDownList,Margin=new Padding(5)}; private int id;
        public BookForm(){Text="Quản lý sách";Padding=new Padding(10);var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=145,AutoScroll=true};
            Add(top,"Mã sách",code);Add(top,"Tên sách",title);Add(top,"Tác giả",author);Add(top,"Thể loại",category);Add(top,"Năm XB",year);Add(top,"Số lượng",qty);
            var add=Ui.Button("Thêm"),edit=Ui.Button("Sửa"),del=Ui.Button("Xóa"),clear=Ui.Button("Làm mới"),find=Ui.Button("Tìm");add.Click+=(s,e)=>Save(false);edit.Click+=(s,e)=>Save(true);del.Click+=Delete;clear.Click+=(s,e)=>Clear();find.Click+=(s,e)=>LoadData();
            top.Controls.Add(add);top.Controls.Add(edit);top.Controls.Add(del);top.Controls.Add(clear);top.Controls.Add(Ui.Label("Tìm kiếm",80));top.Controls.Add(search);top.Controls.Add(find);
            grid.CellClick+=Pick;Controls.Add(grid);Controls.Add(top);Load+=OnLoad;}
        private static void Add(FlowLayoutPanel p,string label,Control c){p.Controls.Add(Ui.Label(label,80));p.Controls.Add(c);}
        private void OnLoad(object s,EventArgs e){author.DataSource=lookup.Authors();author.DisplayMember="AuthorName";author.ValueMember="AuthorId";category.DataSource=lookup.Categories();category.DisplayMember="CategoryName";category.ValueMember="CategoryId";LoadData();}
        private void LoadData(){grid.DataSource=repo.GetAll(search.Text.Trim());}
        private Book Read(){if(string.IsNullOrWhiteSpace(code.Text)||string.IsNullOrWhiteSpace(title.Text))throw new Exception("Mã sách và tên sách không được để trống.");if(!int.TryParse(year.Text,out int y)||y<1000||y>DateTime.Now.Year+1)throw new Exception("Năm xuất bản không hợp lệ.");if(!int.TryParse(qty.Text,out int q)||q<0)throw new Exception("Số lượng không hợp lệ.");return new Book{BookId=id,BookCode=code.Text.Trim(),Title=title.Text.Trim(),AuthorId=(int)author.SelectedValue,CategoryId=(int)category.SelectedValue,PublishYear=y,Quantity=q};}
        private void Save(bool update){try{var b=Read();if(update){if(id==0)throw new Exception("Hãy chọn sách cần sửa.");repo.Update(b);}else repo.Add(b);LoadData();Clear();}catch(Exception ex){MessageBox.Show(ex.Message,"Thông báo");}}
        private void Delete(object s,EventArgs e){if(id==0)return;if(MessageBox.Show("Xóa sách đã chọn?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;try{repo.Delete(id);LoadData();Clear();}catch(Exception ex){MessageBox.Show("Không thể xóa sách đang có dữ liệu liên quan.\n"+ex.Message);}}
        private void Pick(object s,DataGridViewCellEventArgs e){if(e.RowIndex<0)return;var r=grid.Rows[e.RowIndex];id=Convert.ToInt32(r.Cells["BookId"].Value);code.Text=r.Cells["BookCode"].Value.ToString();title.Text=r.Cells["Title"].Value.ToString();year.Text=r.Cells["PublishYear"].Value.ToString();qty.Text=r.Cells["Quantity"].Value.ToString();author.Text=r.Cells["AuthorName"].Value.ToString();category.Text=r.Cells["CategoryName"].Value.ToString();}
        private void Clear(){id=0;code.Clear();title.Clear();year.Text=DateTime.Now.Year.ToString();qty.Text="1";}
    }
}
