using System;
using System.Windows.Forms;
using LibraryManagement.Data;
using LibraryManagement.Utils;
namespace LibraryManagement.Forms
{
    public class BorrowForm:Form
    {
        private readonly LookupRepository lookup=new LookupRepository();private readonly BorrowRepository repo=new BorrowRepository();
        private readonly ComboBox reader=new ComboBox{Width=260,DropDownStyle=ComboBoxStyle.DropDownList,Margin=new Padding(5)},book=new ComboBox{Width=320,DropDownStyle=ComboBoxStyle.DropDownList,Margin=new Padding(5)};
        private readonly NumericUpDown qty=new NumericUpDown{Minimum=1,Maximum=100,Value=1,Width=80,Margin=new Padding(5)};private readonly DateTimePicker borrow=new DateTimePicker{Format=DateTimePickerFormat.Short,Width=120,Margin=new Padding(5)},due=new DateTimePicker{Format=DateTimePickerFormat.Short,Width=120,Margin=new Padding(5)};
        public BorrowForm(){Padding=new Padding(20);var p=new FlowLayoutPanel{Dock=DockStyle.Top,Height=190,FlowDirection=FlowDirection.LeftToRight,WrapContents=true};A(p,"Độc giả",reader,100);A(p,"Sách",book,100);A(p,"Ngày mượn",borrow,100);A(p,"Hạn trả",due,100);A(p,"Số lượng",qty,100);var save=Ui.Button("Lập phiếu mượn",150);save.Click+=Save;p.Controls.Add(new Label{Width=100});p.Controls.Add(save);Controls.Add(p);Load+=(s,e)=>LoadData();}
        private static void A(FlowLayoutPanel p,string l,Control c,int w){p.Controls.Add(Ui.Label(l,w));p.Controls.Add(c);p.SetFlowBreak(c,true);}
        private void LoadData(){reader.DataSource=lookup.Readers();reader.DisplayMember="DisplayName";reader.ValueMember="ReaderId";book.DataSource=lookup.BooksAvailable();book.DisplayMember="DisplayName";book.ValueMember="BookId";borrow.Value=DateTime.Today;due.Value=DateTime.Today.AddDays(7);}
        private void Save(object s,EventArgs e){try{if(reader.SelectedValue==null||book.SelectedValue==null)throw new Exception("Cần có độc giả và sách khả dụng.");if(due.Value.Date<borrow.Value.Date)throw new Exception("Hạn trả không được trước ngày mượn.");string code=repo.CreateBorrow(Convert.ToInt32(reader.SelectedValue),borrow.Value.Date,due.Value.Date,Convert.ToInt32(book.SelectedValue),(int)qty.Value);MessageBox.Show("Tạo phiếu thành công: "+code);LoadData();}catch(Exception ex){MessageBox.Show(ex.Message,"Không thể mượn sách");}}
    }
}
