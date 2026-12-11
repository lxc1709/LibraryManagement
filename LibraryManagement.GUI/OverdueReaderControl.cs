using LibraryManagement.BLL.Services;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class OverdueReaderControl : UserControl
{
    private readonly OverdueReaderService _service = new();

    private readonly DataGridView _grid = new DataGridView
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false
    };

    private readonly TextBox _search = new TextBox
    {
        Width = 230,
        MaxLength = 200
    };

    private readonly Label _countLabel = new Label
    {
        AutoSize = true,
        Text = "Tổng số độc giả quá hạn: 0",
        Margin = new Padding(8, 8, 8, 4)
    };

    private readonly Label _emptyLabel = new Label
    {
        Text = "Hiện không có độc giả nào đang quá hạn trả sách.",
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        Visible = false
    };

    private List<OverdueReader> _readers = new List<OverdueReader>();

    public OverdueReaderControl()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(12);

        BuildInterface();
        LoadData();
    }

    private void BuildInterface()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            AutoScroll = true
        };

        searchPanel.Controls.Add(new Label
        {
            Text = "Tìm độc giả",
            AutoSize = true,
            Margin = new Padding(4, 8, 6, 4)
        });

        _search.Margin = new Padding(4);
        _search.TextChanged += (_, _) => ApplySearch();

        var searchButton = new Button
        {
            Text = "Tìm",
            AutoSize = true
        };

        var refreshButton = new Button
        {
            Text = "Tải lại",
            AutoSize = true
        };

        searchButton.Click += (_, _) => ApplySearch();
        refreshButton.Click += (_, _) => LoadData();

        searchPanel.Controls.Add(_search);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(refreshButton);
        searchPanel.Controls.Add(_countLabel);

        ConfigureGrid();

        var contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        contentPanel.Controls.Add(_grid);
        contentPanel.Controls.Add(_emptyLabel);

        layout.Controls.Add(searchPanel, 0, 0);
        layout.Controls.Add(contentPanel, 0, 1);

        Controls.Add(layout);
    }

    private void ConfigureGrid()
    {
        _grid.Columns.Add(CreateColumn(
            nameof(OverdueReader.ReaderCode),
            "Mã độc giả"));

        _grid.Columns.Add(CreateColumn(
            nameof(OverdueReader.FullName),
            "Họ và tên"));

        _grid.Columns.Add(CreateColumn(
            nameof(OverdueReader.Phone),
            "Số điện thoại"));

        _grid.Columns.Add(CreateColumn(
            nameof(OverdueReader.OverdueBorrowCount),
            "Số phiếu quá hạn"));

        _grid.Columns.Add(CreateColumn(
            nameof(OverdueReader.UnreturnedBookCount),
            "Số sách chưa trả"));

        _grid.Columns.Add(CreateColumn(
            nameof(OverdueReader.MaxOverdueDays),
            "Quá hạn nhiều nhất (ngày)"));
    }

    private static DataGridViewTextBoxColumn CreateColumn(
        string propertyName,
        string header)
    {
        return new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = header,
            Name = propertyName
        };
    }

    public void LoadData()
    {
        try
        {
            _readers = _service.GetOverdueReaders();
            ApplySearch();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể tải danh sách độc giả quá hạn.\n\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ApplySearch()
    {
        string keyword = _search.Text.Trim();

        var filtered = _readers.Where(reader =>
            reader.ReaderCode.Contains(
                keyword, StringComparison.OrdinalIgnoreCase)
            || reader.FullName.Contains(
                keyword, StringComparison.OrdinalIgnoreCase)
            || (reader.Phone ?? "").Contains(
                keyword, StringComparison.OrdinalIgnoreCase)
        ).ToList();

        _grid.DataSource = null;
        _grid.DataSource = filtered;

        _countLabel.Text =
            $"Tổng số độc giả quá hạn: {filtered.Count}";

        _emptyLabel.Visible = filtered.Count == 0;
        _grid.Visible = filtered.Count > 0;
    }
}