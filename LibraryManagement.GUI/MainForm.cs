using LibraryManagement.BLL;

namespace LibraryManagement.GUI;

public class MainForm : Form
{
    private readonly Label _connectionStatus = new()
    {
        AutoSize = true,
        Text = "CSDL: chưa kiểm tra",
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(8, 10, 4, 4)
    };

    public MainForm()
    {
        Text = "Quản lý thư viện";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1050, 650);
        Width = 1250;
        Height = 780;

        var header = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(8, 4, 8, 4),
            WrapContents = false
        };
        var title = new Label
        {
            Text = "QUẢN LÝ THƯ VIỆN",
            AutoSize = true,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(4, 7, 24, 4)
        };
        var checkButton = new Button { Text = "Kiểm tra kết nối database", AutoSize = true };
        checkButton.Click += CheckConnection;
        header.Controls.Add(title);
        header.Controls.Add(checkButton);
        header.Controls.Add(_connectionStatus);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        var authorsPage = new TabPage("Tác giả");
        authorsPage.Controls.Add(new AuthorManagementControl());
        var booksPage = new TabPage("Sách");
        booksPage.Controls.Add(new BookManagementControl());
        tabs.TabPages.Add(authorsPage);
        tabs.TabPages.Add(booksPage);

        Controls.Add(tabs);
        Controls.Add(header);
    }

    private async void CheckConnection(object? sender, EventArgs e)
    {
        _connectionStatus.Text = "CSDL: đang kiểm tra...";
        try
        {
            bool connected = await new ConnectionService().TestConnectionAsync();
            _connectionStatus.Text = connected
                ? "CSDL: kết nối thành công"
                : "CSDL: thất bại; kiểm tra chuỗi kết nối và SQL Server";
        }
        catch (Exception ex)
        {
            _connectionStatus.Text = $"CSDL: lỗi - {ex.Message}";
        }
    }
}
