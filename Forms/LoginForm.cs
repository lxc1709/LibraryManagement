using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagement.Data;
using LibraryManagement.Utils;

namespace LibraryManagement.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox txtUser = Ui.TextBox(220);
        private readonly TextBox txtPass = Ui.TextBox(220);
        private readonly AuthRepository repo = new AuthRepository();

        public LoginForm()
        {
            Text = "Đăng nhập - Library Management"; StartPosition = FormStartPosition.CenterScreen; Size = new Size(430,280); MaximizeBox=false;
            txtPass.UseSystemPasswordChar = true;
            var title=new Label{Text="LIBRARY MANAGEMENT",Dock=DockStyle.Top,Height=55,Font=new Font("Segoe UI",18,FontStyle.Bold),TextAlign=ContentAlignment.MiddleCenter};
            var panel=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.LeftToRight,Padding=new Padding(45,20,20,20),WrapContents=true};
            panel.Controls.Add(Ui.Label("Tên đăng nhập",120));panel.Controls.Add(txtUser);panel.Controls.Add(Ui.Label("Mật khẩu",120));panel.Controls.Add(txtPass);
            panel.SetFlowBreak(txtPass,true);
            var btn=Ui.Button("Đăng nhập",130);btn.Click+=Login;panel.Controls.Add(new Label{Width=120});panel.Controls.Add(btn);
            Controls.Add(panel);Controls.Add(title);AcceptButton=btn;
        }
        private void Login(object sender,EventArgs e)
        {
            try
            {
                if(repo.Login(txtUser.Text.Trim(),txtPass.Text)) { Hide(); var f=new MainForm(); f.FormClosed+=(s,a)=>Close(); f.Show(); }
                else MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.","Đăng nhập",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            catch(Exception ex){MessageBox.Show("Không kết nối được CSDL. Hãy chạy script Database/LibraryManagementDb.sql và kiểm tra App.config.\n\n"+ex.Message,"Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }
    }
}
