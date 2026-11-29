using System;
using System.Windows.Forms;
using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Utils;

namespace LibraryManagement.Forms
{
    public class ReaderForm:Form
    {
        private readonly ReaderRepository repo=new ReaderRepository();private readonly DataGridView grid=Ui.Grid();private readonly TextBox code=Ui.TextBox(),name=Ui.TextBox(),phone=Ui.TextBox(),email=Ui.TextBox(),address=Ui.TextBox(260),search=Ui.TextBox(240);private readonly DateTimePicker dob=new DateTimePicker{Width=150,Format=DateTimePickerFormat.Short,ShowCheckBox=true,Margin=new Padding(5)};private int id;
        public ReaderForm(){Padding=new Padding(10);var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=150,AutoScroll=true};A(top,"Mã độc giả",code);A(top,"Họ tên",name);A(top,"Ngày sinh",dob);A(top,"Điện thoại",phone);A(top,"Email",email);A(top,"Địa chỉ",address);var add=Ui.Button("Thêm"),edit=Ui.Button("Sửa"),del=Ui.Button("Xóa"),clear=Ui.Button("Làm mới"),find=Ui.Button("Tìm");add.Click+=(s,e)=>Save(false);edit.Click+=(s,e)=>Save(true);del.Click+=Delete;clear.Click+=(s,e)=>Clear();find.Click+=(s,e)=>LoadData();top.Controls.Add(add);top.Controls.Add(edit);top.Controls.Add(del);top.Controls.Add(clear);top.Controls.Add(Ui.Label("Tìm kiếm",80));top.Controls.Add(search);top.Controls.Add(find);grid.CellClick+=Pick;Controls.Add(grid);Controls.Add(top);Load+=(s,e)=>LoadData();}
        private static void A(FlowLayoutPanel p,string l,Control c){p.Controls.Add(Ui.Label(l,90));p.Controls.Add(c);}
        private Reader Read(){if(string.IsNullOrWhiteSpace(code.Text)||string.IsNullOrWhiteSpace(name.Text))throw new Exception("Mã độc giả và họ tên không được để trống.");return new Reader{ReaderId=id,ReaderCode=code.Text.Trim(),FullName=name.Text.Trim(),DateOfBirth=dob.Checked?(DateTime?)dob.Value.Date:null,Phone=phone.Text.Trim(),Email=email.Text.Trim(),Address=address.Text.Trim()};}
        private void Save(bool edit){try{var r=Read();if(edit){if(id==0)throw new Exception("Hãy chọn độc giả cần sửa.");repo.Update(r);}else repo.Add(r);LoadData();Clear();}catch(Exception ex){MessageBox.Show(ex.Message);}}
        private void Delete(object s,EventArgs e){if(id==0)return;if(MessageBox.Show("Xóa độc giả đã chọn?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;try{repo.Delete(id);LoadData();Clear();}catch(Exception ex){MessageBox.Show("Không thể xóa độc giả đã có lịch sử mượn.\n"+ex.Message);}}
        private void Pick(object s,DataGridViewCellEventArgs e){if(e.RowIndex<0)return;var r=grid.Rows[e.RowIndex];id=Convert.ToInt32(r.Cells["ReaderId"].Value);code.Text=r.Cells["ReaderCode"].Value.ToString();name.Text=r.Cells["FullName"].Value.ToString();phone.Text=r.Cells["Phone"].Value?.ToString();email.Text=r.Cells["Email"].Value?.ToString();address.Text=r.Cells["Address"].Value?.ToString();if(r.Cells["DateOfBirth"].Value!=DBNull.Value){dob.Value=Convert.ToDateTime(r.Cells["DateOfBirth"].Value);dob.Checked=true;}else dob.Checked=false;}
        private void LoadData(){grid.DataSource=repo.GetAll(search.Text.Trim());}private void Clear(){id=0;code.Clear();name.Clear();phone.Clear();email.Clear();address.Clear();dob.Checked=false;}
    }
}
