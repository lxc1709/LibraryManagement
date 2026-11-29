using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagement.Data;

namespace LibraryManagement.Forms
{
    public class MainForm : Form
    {
        private readonly Panel content=new Panel{Dock=DockStyle.Fill};
        private readonly Label lblStats=new Label{Dock=DockStyle.Fill,Font=new Font("Segoe UI",16),TextAlign=ContentAlignment.MiddleCenter};
        public MainForm()
        {
            Text="Library Management System";WindowState=FormWindowState.Maximized;MinimumSize=new Size(1000,650);
            var menu=new FlowLayoutPanel{Dock=DockStyle.Left,Width=190,FlowDirection=FlowDirection.TopDown,Padding=new Padding(10),BackColor=Color.Gainsboro};
            var logo=new Label{Text="THƯ VIỆN",Width=165,Height=60,Font=new Font("Segoe UI",17,FontStyle.Bold),TextAlign=ContentAlignment.MiddleCenter};menu.Controls.Add(logo);
            Add(menu,"Dashboard",()=>ShowDashboard());Add(menu,"Sách",()=>Open(new BookForm()));Add(menu,"Tác giả",()=>Open(new AuthorForm()));Add(menu,"Thể loại",()=>Open(new CategoryForm()));
            Add(menu,"Độc giả",()=>Open(new ReaderForm()));Add(menu,"Mượn sách",()=>Open(new BorrowForm()));Add(menu,"Trả sách",()=>Open(new ReturnForm()));Add(menu,"Báo cáo",()=>Open(new ReportForm()));
            var exit=new Button{Text="Đăng xuất",Width=165,Height=38,Margin=new Padding(3,30,3,3)};exit.Click+=(s,e)=>Close();menu.Controls.Add(exit);
            Controls.Add(content);Controls.Add(menu);ShowDashboard();
        }
        private static void Add(Control p,string text,Action action){var b=new Button{Text=text,Width=165,Height=40,Margin=new Padding(3,5,3,0)};b.Click+=(s,e)=>action();p.Controls.Add(b);}
        private void Open(Form f){f.TopLevel=false;f.FormBorderStyle=FormBorderStyle.None;f.Dock=DockStyle.Fill;content.Controls.Clear();content.Controls.Add(f);f.Show();}
        private void ShowDashboard()
        {
            content.Controls.Clear();content.Controls.Add(lblStats);
            try{var r=new ReportRepository();int books=r.Scalar("SELECT COUNT(*) FROM Books"),readers=r.Scalar("SELECT COUNT(*) FROM Readers"),borrowing=r.Scalar("SELECT COUNT(*) FROM BorrowDetails WHERE ReturnedQuantity<Quantity"),overdue=r.Scalar("SELECT COUNT(*) FROM BorrowSlips bs JOIN BorrowDetails bd ON bs.BorrowId=bd.BorrowId WHERE bd.ReturnedQuantity<bd.Quantity AND bs.DueDate<CAST(GETDATE() AS date)");
            lblStats.Text=$"TỔNG QUAN THƯ VIỆN\n\nĐầu sách: {books}        Độc giả: {readers}\n\nKhoản mượn đang mở: {borrowing}        Quá hạn: {overdue}";}
            catch(Exception ex){lblStats.Text="Chưa kết nối được CSDL.\n"+ex.Message;}
        }
    }
}
