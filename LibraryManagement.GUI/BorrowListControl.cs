using LibraryManagement.BLL.Services;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class BorrowListControl : UserControl
{
    private readonly BorrowService _borrowService = new();
    private readonly ReaderService _readerService = new();
    private readonly BookService _bookService = new();

    private readonly TextBox _searchBox = new();
    private readonly DataGridView _borrowGrid = new();
    private readonly DataGridView _detailGrid = new();

    private readonly NumericUpDown _returnQuantity = new()
    {
        Minimum = 1,
        Maximum = 100,
        Value = 1,
        Width = 100
    };

    private readonly Label _borrowCountLabel = new()
    {
        AutoSize = true,
        Text = "Tổng số phiếu: 0",
        Margin = new Padding(8, 8, 8, 4)
    };

    private List<BorrowRow> _allBorrows = new();

    public BorrowListControl()
    {
        Dock = DockStyle.Fill;

        BuildInterface();
        LoadData();
    }

    private void BuildInterface()
    {
        var title = new Label
        {
            Text = "QUẢN LÝ PHIẾU MƯỢN",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(5),
            WrapContents = false
        };

        var searchLabel = new Label
        {
            Text = "Tìm kiếm:",
            AutoSize = true,
            Margin = new Padding(4, 8, 4, 4)
        };

        _searchBox.Width = 260;
        _searchBox.Margin = new Padding(4);

        var searchButton = CreateButton("Tìm kiếm");
        var refreshButton = CreateButton("Tải lại");

        searchButton.Click += (_, _) => SearchBorrows();
        refreshButton.Click += (_, _) => LoadData();

        _searchBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchBorrows();
                e.SuppressKeyPress = true;
            }
        };

        searchPanel.Controls.Add(searchLabel);
        searchPanel.Controls.Add(_searchBox);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(refreshButton);
        searchPanel.Controls.Add(_borrowCountLabel);

        ConfigureGrid(_borrowGrid);
        ConfigureGrid(_detailGrid);

        _borrowGrid.Columns.Add(CreateColumn(
            nameof(BorrowRow.BorrowCode), "Mã phiếu"));

        _borrowGrid.Columns.Add(CreateColumn(
            nameof(BorrowRow.ReaderName), "Tên độc giả"));

        _borrowGrid.Columns.Add(CreateColumn(
            nameof(BorrowRow.BorrowDate), "Ngày mượn"));

        _borrowGrid.Columns.Add(CreateColumn(
            nameof(BorrowRow.DueDate), "Hạn trả"));

        _borrowGrid.Columns.Add(CreateColumn(
            nameof(BorrowRow.Status), "Trạng thái"));

        _detailGrid.Columns.Add(CreateColumn(
            nameof(BorrowDetailRow.BorrowDetailID), "Mã chi tiết"));

        _detailGrid.Columns.Add(CreateColumn(
            nameof(BorrowDetailRow.BookTitle), "Tên sách"));

        _detailGrid.Columns.Add(CreateColumn(
            nameof(BorrowDetailRow.Quantity), "Số lượng mượn"));

        _detailGrid.Columns.Add(CreateColumn(
            nameof(BorrowDetailRow.ReturnedQuantity), "Đã trả"));

        _detailGrid.Columns.Add(CreateColumn(
            nameof(BorrowDetailRow.RemainingQuantity), "Chưa trả"));

        _detailGrid.Columns.Add(CreateColumn(
            nameof(BorrowDetailRow.Status), "Trạng thái"));

        _borrowGrid.SelectionChanged += (_, _) =>
            LoadSelectedDetails();

        // Tiêu đề danh sách phiếu mượn
        var borrowTitle = CreateSectionTitle(
            "DANH SÁCH PHIẾU MƯỢN");

        // Tiêu đề chi tiết phiếu
        var detailTitle = CreateSectionTitle(
            "CHI TIẾT PHIẾU MƯỢN");

        // Khu vực trả sách và hủy phiếu
        var returnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(5),
            WrapContents = false
        };

        var quantityLabel = new Label
        {
            Text = "Số lượng trả:",
            AutoSize = true,
            Margin = new Padding(4, 8, 4, 4)
        };

        var returnButton = CreateButton("Trả sách");
        var cancelButton = CreateButton("Hủy phiếu");

        returnButton.Click += (_, _) => ReturnBook();
        cancelButton.Click += (_, _) => CancelBorrow();

        returnPanel.Controls.Add(quantityLabel);
        returnPanel.Controls.Add(_returnQuantity);
        returnPanel.Controls.Add(returnButton);
        returnPanel.Controls.Add(cancelButton);

        // Bảng bố cục khu vực danh sách phiếu
        var borrowPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(3)
        };

        borrowPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        borrowPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 32));

        borrowPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        borrowPanel.Controls.Add(borrowTitle, 0, 0);
        borrowPanel.Controls.Add(_borrowGrid, 0, 1);

        // Bảng bố cục khu vực chi tiết phiếu
        var detailPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(3)
        };

        detailPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        detailPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 32));

        detailPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        detailPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 50));

        detailPanel.Controls.Add(detailTitle, 0, 0);
        detailPanel.Controls.Add(_detailGrid, 0, 1);
        detailPanel.Controls.Add(returnPanel, 0, 2);

        // Khu vực chính gồm danh sách và chi tiết
        var contentPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(3)
        };

        contentPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        contentPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        contentPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        contentPanel.Controls.Add(borrowPanel, 0, 0);
        contentPanel.Controls.Add(detailPanel, 0, 1);

        // Bố cục tổng thể
        var rootPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };

        rootPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        rootPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 45));

        rootPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 48));

        rootPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        rootPanel.Controls.Add(title, 0, 0);
        rootPanel.Controls.Add(searchPanel, 0, 1);
        rootPanel.Controls.Add(contentPanel, 0, 2);

        Controls.Add(rootPanel);
    }

    private Label CreateSectionTitle(string text)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        grid.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.AutoGenerateColumns = false;
    }

    private DataGridViewTextBoxColumn CreateColumn(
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

    private Button CreateButton(string text)
    {
        return new Button
        {
            Text = text,
            Width = 105,
            Height = 30,
            Margin = new Padding(5, 2, 5, 2)
        };
    }

    // Tải toàn bộ danh sách phiếu mượn
    public void LoadData()
    {
        try
        {
            _searchBox.Clear();

            var readers = _readerService.GetAllReaders();

            var readerNames = readers.ToDictionary(
                r => r.ReaderID,
                r => r.FullName);

            var borrows = _borrowService.GetAllBorrows();

            _allBorrows = borrows.Select(b => new BorrowRow
            {
                BorrowID = b.BorrowID,
                BorrowCode = b.BorrowCode,
                ReaderID = b.ReaderID,

                ReaderName = readerNames.ContainsKey(b.ReaderID)
                    ? readerNames[b.ReaderID]
                    : "Không xác định",

                BorrowDate = b.BorrowDate.ToString("dd/MM/yyyy"),
                DueDate = b.DueDate.ToString("dd/MM/yyyy"),
                Status = b.Status
            }).ToList();

            DisplayBorrows(_allBorrows);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể tải danh sách phiếu mượn.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Hiển thị danh sách phiếu lên bảng
    private void DisplayBorrows(List<BorrowRow> borrows)
    {
        _borrowGrid.DataSource = null;
        _detailGrid.DataSource = null;

        _borrowGrid.DataSource = borrows;

        _borrowCountLabel.Text =
            $"Tổng số phiếu: {borrows.Count}";

        if (_borrowGrid.Rows.Count > 0)
        {
            _borrowGrid.ClearSelection();

            _borrowGrid.CurrentCell =
                _borrowGrid.Rows[0].Cells[0];

            _borrowGrid.Rows[0].Selected = true;

            LoadSelectedDetails();
        }
    }

    // Tìm kiếm phiếu mượn
    private void SearchBorrows()
    {
        string keyword = _searchBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(keyword))
        {
            DisplayBorrows(_allBorrows);
            return;
        }

        var results = _allBorrows
            .Where(b =>
                b.BorrowCode.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                b.ReaderName.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                b.Status.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        DisplayBorrows(results);
    }

    // Tải chi tiết của phiếu đang chọn
    private void LoadSelectedDetails()
    {
        if (_borrowGrid.CurrentRow?.DataBoundItem
            is not BorrowRow borrow)
        {
            _detailGrid.DataSource = null;
            return;
        }

        try
        {
            var books = _bookService.GetAllBooks();

            var bookNames = books.ToDictionary(
                b => b.BookID,
                b => b.BookName);

            var details =
                _borrowService.GetBorrowDetails(borrow.BorrowID);

            var rows = details.Select(d => new BorrowDetailRow
            {
                BorrowDetailID = d.BorrowDetailID,
                BookID = d.BookID,

                BookTitle = bookNames.ContainsKey(d.BookID)
                    ? bookNames[d.BookID]
                    : "Không xác định",

                Quantity = d.Quantity,
                ReturnedQuantity = d.ReturnedQuantity,
                RemainingQuantity = d.RemainingQuantity,
                Status = d.Status
            }).ToList();

            _detailGrid.DataSource = null;
            _detailGrid.DataSource = rows;

            _returnQuantity.Value = 1;

            if (_detailGrid.Rows.Count > 0)
            {
                _detailGrid.ClearSelection();

                _detailGrid.CurrentCell =
                    _detailGrid.Rows[0].Cells[0];

                _detailGrid.Rows[0].Selected = true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể tải chi tiết phiếu mượn.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Xử lý trả sách
    private void ReturnBook()
    {
        if (_detailGrid.CurrentRow?.DataBoundItem
            is not BorrowDetailRow detail)
        {
            MessageBox.Show("Vui lòng chọn sách cần trả.");
            return;
        }

        if (detail.RemainingQuantity <= 0)
        {
            MessageBox.Show("Sách này đã được trả đủ.");
            return;
        }

        int quantity = (int)_returnQuantity.Value;

        if (quantity > detail.RemainingQuantity)
        {
            MessageBox.Show(
                $"Số lượng chưa trả chỉ còn {detail.RemainingQuantity} cuốn.");
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Sách: {detail.BookTitle}\n" +
            $"Số lượng trả: {quantity}\n\n" +
            "Bạn có chắc chắn muốn xác nhận trả sách?",
            "Xác nhận trả sách",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        try
        {
            bool success = _borrowService.ReturnBook(
                detail.BorrowDetailID,
                quantity);

            if (success)
            {
                MessageBox.Show(
                    "Trả sách thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadData();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể trả sách.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            LoadData();
        }
    }

    // Xử lý hủy phiếu
    private void CancelBorrow()
    {
        if (_borrowGrid.CurrentRow?.DataBoundItem
            is not BorrowRow borrow)
        {
            MessageBox.Show("Vui lòng chọn phiếu cần hủy.");
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Bạn có chắc chắn muốn hủy phiếu {borrow.BorrowCode}?\n" +
            "Chỉ có thể hủy phiếu chưa trả bất kỳ cuốn sách nào.",
            "Xác nhận hủy phiếu",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        try
        {
            bool success =
                _borrowService.CancelBorrow(borrow.BorrowID);

            if (success)
            {
                MessageBox.Show(
                    "Hủy phiếu mượn thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadData();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể hủy phiếu.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private class BorrowRow
    {
        public int BorrowID { get; set; }

        public string BorrowCode { get; set; } = "";

        public int ReaderID { get; set; }

        public string ReaderName { get; set; } = "";

        public string BorrowDate { get; set; } = "";

        public string DueDate { get; set; } = "";

        public string Status { get; set; } = "";
    }

    private class BorrowDetailRow
    {
        public int BorrowDetailID { get; set; }

        public int BookID { get; set; }

        public string BookTitle { get; set; } = "";

        public int Quantity { get; set; }

        public int ReturnedQuantity { get; set; }

        public int RemainingQuantity { get; set; }

        public string Status { get; set; } = "";
    }
}