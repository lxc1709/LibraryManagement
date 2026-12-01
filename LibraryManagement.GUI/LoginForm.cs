using LibraryManagement.BLL.Services;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class LoginForm : Form
{
    private readonly AccountService _accountService = new();

    private readonly TextBox _username = new();
    private readonly TextBox _password = new();

    public Account? LoggedInAccount { get; private set; }

    public LoginForm()
    {
        Text = "Đăng nhập hệ thống";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Width = 420;
        Height = 330;
        Font = new Font("Segoe UI", 10);

        BuildInterface();
    }

    private void BuildInterface()
    {
        var title = new Label
        {
            Text = "ĐĂNG NHẬP QUẢN LÝ THƯ VIỆN",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 75,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(25, 15, 25, 10),
            ColumnCount = 2,
            RowCount = 3
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));

        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));

        _username.Dock = DockStyle.Fill;
        _username.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _username.Margin = new Padding(5, 12, 5, 12);

        _password.Dock = DockStyle.Fill;
        _password.UseSystemPasswordChar = true;
        _password.Margin = new Padding(5, 12, 5, 12);

        var usernameLabel = new Label
        {
            Text = "Tài khoản:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0)
        };

        var passwordLabel = new Label
        {
            Text = "Mật khẩu:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0)
        };

        panel.Controls.Add(usernameLabel, 0, 0);
        panel.Controls.Add(_username, 1, 0);

        panel.Controls.Add(passwordLabel, 0, 1);
        panel.Controls.Add(_password, 1, 1);

        var loginButton = new Button
        {
            Text = "ĐĂNG NHẬP",
            Width = 140,
            Height = 38,
            Anchor = AnchorStyles.None
        };

        loginButton.Click += LoginButton_Click;

        panel.Controls.Add(loginButton, 1, 2);

        AcceptButton = loginButton;

        Controls.Add(panel);
        Controls.Add(title);
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        try
        {
            Account? account = _accountService.Login(
                _username.Text,
                _password.Text);

            if (account == null)
            {
                MessageBox.Show(
                    "Tên đăng nhập hoặc mật khẩu không chính xác, " +
                    "hoặc tài khoản đã bị khóa.",
                    "Đăng nhập thất bại",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                _password.Clear();
                _password.Focus();
                return;
            }

            if (account.Role != "Admin" &&
                account.Role != "Librarian")
            {
                MessageBox.Show(
                    "Tài khoản không có quyền truy cập ứng dụng quản lý.",
                    "Không có quyền truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            LoggedInAccount = account;

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể đăng nhập:\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}