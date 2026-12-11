using LibraryManagement.BLL;
using LibraryManagement.Models;
using System.Drawing;

namespace LibraryManagement.GUI;

public class MainForm : Form
{
    private readonly Account _currentAccount;
    private readonly Panel _sidebar = new();
    private readonly Panel _pageHost = new();
    private readonly Label _pageTitle = new();
    private readonly Label _connectionStatus = new();
    private Button? _selectedButton;

    private readonly AuthorManagementControl _authorsControl;
    private readonly CategoryManagementControl _categoriesControl;
    private readonly PublisherManagementControl _publishersControl;
    private readonly BookManagementControl _booksControl;
    private readonly ReaderManagementControl _readersControl;
    private readonly BorrowManagementControl _borrowControl;
    private readonly BorrowListControl _borrowListControl;
    private readonly OverdueReaderControl _overdueReaderControl;

    private static readonly Color Navy = Color.FromArgb(25, 43, 75);
    private static readonly Color NavyLight = Color.FromArgb(35, 56, 91);
    private static readonly Color Blue = Color.FromArgb(48, 112, 210);
    private static readonly Color Background = Color.FromArgb(243, 246, 251);
    private static readonly Color TextColor = Color.FromArgb(45, 55, 72);

    public MainForm(Account account)
    {
        _currentAccount = account;

        Text = "Library Management System";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 700);
        BackColor = Background;
        Font = new Font("Segoe UI", 9F);

        _authorsControl = new AuthorManagementControl();
        _categoriesControl = new CategoryManagementControl();
        _publishersControl = new PublisherManagementControl();
        _booksControl = new BookManagementControl();
        _readersControl = new ReaderManagementControl();
        _borrowControl = new BorrowManagementControl(_currentAccount.AccountID);
        _borrowListControl = new BorrowListControl();
        _overdueReaderControl = new OverdueReaderControl();

        _booksControl.ManageAuthorsRequested += (_, _) =>
            ShowPage(_authorsControl, "Quản lý tác giả");

        _booksControl.ManageCategoriesRequested += (_, _) =>
            ShowPage(_categoriesControl, "Quản lý thể loại");

        BuildLayout();
        ShowDashboard();
    }

    private void BuildLayout()
    {
        _sidebar.Dock = DockStyle.Left;
        _sidebar.Width = 238;
        _sidebar.BackColor = Navy;

        var brand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 112,
            BackColor = Navy
        };

        brand.Controls.Add(new Label
        {
            Text = "LIBRARY",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            Location = new Point(22, 20),
            AutoSize = true
        });

        brand.Controls.Add(new Label
        {
            Text = "MANAGEMENT SYSTEM",
            ForeColor = Color.LightSteelBlue,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            Location = new Point(25, 62),
            AutoSize = true
        });

        _sidebar.Controls.Add(brand);

        var menuTitle = new Label
        {
            Text = "DANH MỤC CHỨC NĂNG",
            ForeColor = Color.LightSteelBlue,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            Location = new Point(20, 123),
            AutoSize = true
        };

        _sidebar.Controls.Add(menuTitle);

        AddMenu("▦   Tổng quan", 151, ShowDashboard);

        AddMenu("✎   Quản lý tác giả", 198, () =>
            ShowPage(_authorsControl, "Quản lý tác giả"));

        AddMenu("▤   Quản lý thể loại", 245, () =>
            ShowPage(_categoriesControl, "Quản lý thể loại"));

        AddMenu("▧   Quản lý nhà xuất bản", 292, () =>
            ShowPage(_publishersControl, "Quản lý nhà xuất bản"));

        AddMenu("▣   Quản lý sách", 339, () =>
        {
            _booksControl.RefreshLookups();
            ShowPage(_booksControl, "Quản lý sách");
        });

        AddMenu("♙   Quản lý độc giả", 386, () =>
            ShowPage(_readersControl, "Quản lý độc giả"));

        AddMenu("⚠   Độc giả quá hạn", 433, () =>
        {
            _overdueReaderControl.LoadData();
            ShowPage(_overdueReaderControl, "Độc giả quá hạn");
        });

        AddMenu("⇄   Lập phiếu mượn", 480, () =>
        {
            _borrowControl.RefreshData();
            ShowPage(_borrowControl, "Lập phiếu mượn");
        });

        AddMenu("↩   Quản lý mượn - trả", 527, () =>
        {
            _borrowListControl.LoadData();
            ShowPage(_borrowListControl, "Quản lý phiếu mượn và trả sách");
        });

        var exitButton = new Button
        {
            Text = "⏻   Thoát ứng dụng",
            Dock = DockStyle.Bottom,
            Height = 48,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(19, 35, 63),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(18, 0, 0, 0),
            Cursor = Cursors.Hand
        };

        exitButton.FlatAppearance.BorderSize = 0;
        exitButton.Click += (_, _) => Close();
        _sidebar.Controls.Add(exitButton);

        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Color.White,
            Padding = new Padding(24, 0, 22, 0)
        };

        _pageTitle.AutoSize = true;
        _pageTitle.Text = "Tổng quan thư viện";
        _pageTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        _pageTitle.ForeColor = Navy;
        _pageTitle.Location = new Point(24, 17);
        topBar.Controls.Add(_pageTitle);

        var accountLabel = new Label
        {
            Text = $"Xin chào, {_currentAccount.Username}  |  {_currentAccount.Role}",
            AutoSize = true,
            ForeColor = TextColor,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(720, 25)
        };

        topBar.Controls.Add(accountLabel);

        topBar.Resize += (_, _) =>
        {
            accountLabel.Left = topBar.ClientSize.Width - accountLabel.Width - 24;
        };

        _connectionStatus.AutoSize = true;
        _connectionStatus.Text = "CSDL: chưa kiểm tra";
        _connectionStatus.ForeColor = Color.Gray;
        _connectionStatus.Location = new Point(24, 8);

        var checkButton = new Button
        {
            Text = "Kiểm tra kết nối",
            Size = new Size(140, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Blue,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(850, 17),
            Cursor = Cursors.Hand
        };

        checkButton.FlatAppearance.BorderSize = 0;
        checkButton.Click += CheckConnection;
        topBar.Controls.Add(checkButton);

        topBar.Resize += (_, _) =>
        {
            checkButton.Left = topBar.ClientSize.Width - checkButton.Width - 22;
            accountLabel.Left = checkButton.Left - accountLabel.Width - 22;
        };

        var statusBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 30,
            BackColor = Color.White
        };

        statusBar.Controls.Add(_connectionStatus);

        _pageHost.Dock = DockStyle.Fill;
        _pageHost.BackColor = Background;
        _pageHost.Padding = new Padding(18);

        Controls.Add(_pageHost);
        Controls.Add(statusBar);
        Controls.Add(topBar);
        Controls.Add(_sidebar);
    }

    private void AddMenu(string text, int top, Action action)
    {
        var button = new Button
        {
            Text = text,
            Location = new Point(10, top),
            Size = new Size(218, 40),
            FlatStyle = FlatStyle.Flat,
            BackColor = Navy,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            Font = new Font("Segoe UI", 9F),
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = NavyLight;

        button.Click += (_, _) =>
        {
            if (_selectedButton != null)
                _selectedButton.BackColor = Navy;

            _selectedButton = button;
            button.BackColor = Blue;
            action();
        };

        _sidebar.Controls.Add(button);

        if (text.Contains("Tổng quan"))
        {
            _selectedButton = button;
            button.BackColor = Blue;
        }
    }

    private void ShowDashboard()
    {
        if (_selectedButton != null)
            _selectedButton.BackColor = Blue;

        _pageTitle.Text = "Tổng quan thư viện";
        _pageHost.Controls.Clear();

        var dashboard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Background,
            Padding = new Padding(12)
        };

        var welcomeCard = new Panel
        {
            Dock = DockStyle.Top,
            Height = 150,
            BackColor = Color.White,
            Padding = new Padding(24)
        };

        welcomeCard.Controls.Add(new Label
        {
            Text = $"Xin chào, {_currentAccount.Username}!",
            AutoSize = true,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Navy,
            Location = new Point(24, 25)
        });

        welcomeCard.Controls.Add(new Label
        {
            Text = "Chào mừng bạn đến với hệ thống quản lý thư viện.",
            AutoSize = true,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Location = new Point(27, 68)
        });

        welcomeCard.Controls.Add(new Label
        {
            Text = "Sử dụng danh mục bên trái để quản lý dữ liệu thư viện.",
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = TextColor,
            Location = new Point(27, 100)
        });

        var infoPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 190,
            BackColor = Color.White,
            Margin = new Padding(0, 18, 0, 0)
        };

        infoPanel.Controls.Add(new Label
        {
            Text = "CÁC CHỨC NĂNG CHÍNH",
            AutoSize = true,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Navy,
            Location = new Point(24, 20)
        });

        infoPanel.Controls.Add(CreateInfoLabel(
            "01", "Quản lý danh mục",
            "Tác giả, thể loại, nhà xuất bản, sách và độc giả.", 58));

        infoPanel.Controls.Add(CreateInfoLabel(
            "02", "Quản lý mượn sách",
            "Tạo phiếu mượn và theo dõi chi tiết phiếu.", 98));

        infoPanel.Controls.Add(CreateInfoLabel(
            "03", "Theo dõi trả sách",
            "Ghi nhận trả sách, hủy phiếu và cập nhật tồn kho.", 138));

        var note = new Label
        {
            Dock = DockStyle.Top,
            Height = 48,
            Text = "Lưu ý: Số liệu trên các màn hình được lấy trực tiếp từ cơ sở dữ liệu.",
            ForeColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0)
        };

        dashboard.Controls.Add(note);
        dashboard.Controls.Add(infoPanel);
        dashboard.Controls.Add(welcomeCard);

        _pageHost.Controls.Add(dashboard);
    }

    private static Label CreateInfoLabel(
        string number, string title, string description, int top)
    {
        return new Label
        {
            Text = $"{number}     {title}     —     {description}",
            AutoSize = true,
            Location = new Point(27, top),
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = TextColor
        };
    }

    private void ShowPage(UserControl page, string title)
    {
        _pageTitle.Text = title;
        _pageHost.Controls.Clear();

        page.Dock = DockStyle.Fill;
        _pageHost.Controls.Add(page);
        page.BringToFront();
    }

    private async void CheckConnection(object? sender, EventArgs e)
    {
        _connectionStatus.Text = "CSDL: đang kiểm tra...";
        _connectionStatus.ForeColor = Color.DarkOrange;

        try
        {
            bool connected = await new ConnectionService().TestConnectionAsync();

            _connectionStatus.Text = connected
                ? "CSDL: kết nối thành công"
                : "CSDL: thất bại; kiểm tra chuỗi kết nối và SQL Server";

            _connectionStatus.ForeColor =
                connected ? Color.ForestGreen : Color.Firebrick;
        }
        catch (Exception ex)
        {
            _connectionStatus.Text = $"CSDL: lỗi - {ex.Message}";
            _connectionStatus.ForeColor = Color.Firebrick;
        }
    }
}