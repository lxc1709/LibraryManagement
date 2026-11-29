namespace LibraryManagement.GUI;
public class MainForm : Form
{
    private readonly Button _testButton = new() { Text = "Kiểm tra kết nối database", AutoSize = true, Left = 30, Top = 30 };
    private readonly Label _status = new() { Left = 30, Top = 80, AutoSize = true };
    public MainForm()
    {
        Text = "Library Management";
        Width = 500; Height = 250;
        Controls.Add(_testButton); Controls.Add(_status);
        _testButton.Click += async (_, _) =>
        {
            _status.Text = "Đang kiểm tra...";
            try {
                var service = new LibraryManagement.BLL.ConnectionService();
                _status.Text = await service.TestConnectionAsync() ? "Kết nối thành công!" : "Kết nối thất bại. Kiểm tra chuỗi kết nối.";
            } catch { _status.Text = "Kết nối thất bại."; }
        };
    }
}
