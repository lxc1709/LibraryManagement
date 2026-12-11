using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagement.BLL.Services;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class BorrowListControl : UserControl
{
    private readonly BorrowService _borrowService = new();
    private readonly ReaderService _readerService = new();
    private readonly BookService _bookService = new();
    private readonly ReturnHistoryService _historyService = new();

    private readonly TextBox _searchBox = new();
    private readonly DataGridView _borrowGrid = new();
    private readonly DataGridView _detailGrid = new();
    private readonly ComboBox _statusFilter = new();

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
        Text = "Tổng số phiếu: 0"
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
            Dock = DockStyle.Top,
            Height = 42,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(5),
            WrapContents = false
        };

        _searchBox.Width = 220;
        _searchBox.Margin = new Padding(4);

        var searchButton = CreateButton("Tìm kiếm");
        var refreshButton = CreateButton("Tải lại");

        _statusFilter.Width = 150;
        _statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _statusFilter.Items.AddRange(new object[]
        {
            "Tất cả phiếu",
            "Chỉ phiếu quá hạn"
        });
        _statusFilter.SelectedIndex = 0;

        searchButton.Click += (_, _) => SearchBorrows();
        refreshButton.Click += (_, _) => LoadData();
        _statusFilter.SelectedIndexChanged += (_, _) => SearchBorrows();

        _searchBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchBorrows();
                e.SuppressKeyPress = true;
            }
        };

        searchPanel.Controls.Add(new Label
        {
            Text = "Tìm kiếm:",
            AutoSize = true,
            Margin = new Padding(4, 8, 4, 4)
        });

        searchPanel.Controls.Add(_searchBox);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(refreshButton);
        searchPanel.Controls.Add(_statusFilter);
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
            nameof(BorrowRow.OverdueDays), "Số ngày quá hạn"));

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

        _borrowGrid.SelectionChanged += (_, _) => LoadSelectedDetails();

        var borrowTitle = CreateSectionTitle("DANH SÁCH PHIẾU MƯỢN");
        var detailTitle = CreateSectionTitle("CHI TIẾT PHIẾU MƯỢN");

        var returnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 45,
            Padding = new Padding(5),
            WrapContents = false
        };

        var returnButton = CreateButton("Trả sách");
        var cancelButton = CreateButton("Hủy phiếu");
        var historyButton = CreateButton("Lịch sử trả sách");

        historyButton.Width = 145;

        returnButton.Click += (_, _) => ReturnBook();
        cancelButton.Click += (_, _) => CancelBorrow();
        historyButton.Click += (_, _) => ShowReturnHistory();

        returnPanel.Controls.Add(new Label
        {
            Text = "Số lượng trả:",
            AutoSize = true,
            Margin = new Padding(4, 8, 4, 4)
        });

        returnPanel.Controls.Add(_returnQuantity);
        returnPanel.Controls.Add(returnButton);
        returnPanel.Controls.Add(cancelButton);
        returnPanel.Controls.Add(historyButton);

        var borrowPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 0, 8)
        };

        borrowPanel.Controls.Add(_borrowGrid);
        borrowPanel.Controls.Add(borrowTitle);

        var detailPanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        detailPanel.Controls.Add(_detailGrid);
        detailPanel.Controls.Add(returnPanel);
        detailPanel.Controls.Add(detailTitle);

        var contentLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        contentLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        contentLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 48));

        contentLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 52));

        contentLayout.Controls.Add(borrowPanel, 0, 0);
        contentLayout.Controls.Add(detailPanel, 0, 1);

        Controls.Add(contentLayout);
        Controls.Add(searchPanel);
        Controls.Add(title);
    }

    private Label CreateSectionTitle(string text)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 30,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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

    public void LoadData()
    {
        try
        {
            var readers = _readerService.GetAllReaders();

            var readerNames = readers.ToDictionary(
                r => r.ReaderID,
                r => r.FullName);

            var borrows = _borrowService.GetAllBorrows();

            _allBorrows = borrows.Select(b =>
            {
                int overdueDays = 0;

                if (b.Status == BorrowStatus.Overdue)
                {
                    overdueDays = Math.Max(
                        0,
                        (DateTime.Today - b.DueDate.Date).Days);
                }

                return new BorrowRow
                {
                    BorrowID = b.BorrowID,
                    BorrowCode = b.BorrowCode,
                    ReaderID = b.ReaderID,
                    ReaderName = readerNames.ContainsKey(b.ReaderID)
                        ? readerNames[b.ReaderID]
                        : "Không xác định",
                    BorrowDate = b.BorrowDate.ToString("dd/MM/yyyy"),
                    DueDate = b.DueDate.ToString("dd/MM/yyyy"),
                    OverdueDays = overdueDays,
                    Status = b.Status
                };
            }).ToList();

            SearchBorrows();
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

    private void SearchBorrows()
    {
        string keyword = _searchBox.Text.Trim();

        var results = _allBorrows.AsEnumerable();

        if (_statusFilter.SelectedIndex == 1)
        {
            results = results.Where(b =>
                b.Status == BorrowStatus.Overdue);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            results = results.Where(b =>
                b.BorrowCode.Contains(
                    keyword, StringComparison.OrdinalIgnoreCase)
                ||
                b.ReaderName.Contains(
                    keyword, StringComparison.OrdinalIgnoreCase)
                ||
                b.Status.Contains(
                    keyword, StringComparison.OrdinalIgnoreCase));
        }

        DisplayBorrows(results.ToList());
    }

    private void DisplayBorrows(List<BorrowRow> borrows)
    {
        _borrowGrid.DataSource = null;
        _borrowGrid.DataSource = borrows;

        _borrowCountLabel.Text = $"Tổng số phiếu: {borrows.Count}";

        if (_borrowGrid.Rows.Count > 0)
        {
            _borrowGrid.ClearSelection();
            _borrowGrid.Rows[0].Selected = true;
            _borrowGrid.CurrentCell = _borrowGrid.Rows[0].Cells[0];

            LoadSelectedDetails();
        }
        else
        {
            _detailGrid.DataSource = null;
        }
    }

    private void LoadSelectedDetails()
    {
        if (_borrowGrid.CurrentRow?.DataBoundItem is not BorrowRow borrow)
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

            var details = _borrowService.GetBorrowDetails(borrow.BorrowID);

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

    // Hiển thị lịch sử trả sách của phiếu đang chọn
    private void ShowReturnHistory()
    {
        if (_borrowGrid.CurrentRow?.DataBoundItem is not BorrowRow borrow)
        {
            MessageBox.Show("Vui lòng chọn phiếu mượn cần xem lịch sử.");
            return;
        }

        try
        {
            var histories = _historyService.GetByBorrowID(borrow.BorrowID);

            if (histories.Count == 0)
            {
                MessageBox.Show(
                    "Phiếu mượn này chưa có lịch sử trả sách.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using Form historyForm = new Form
            {
                Text = $"LỊCH SỬ TRẢ SÁCH - {borrow.BorrowCode}",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(1000, 520),
                MinimumSize = new Size(800, 400),
                Font = new Font("Segoe UI", 9),
                BackColor = Color.White
            };

            var title = new Label
            {
                Text = $"LỊCH SỬ TRẢ SÁCH - {borrow.BorrowCode}",
                Dock = DockStyle.Top,
                Height = 45,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            var filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(10, 5, 5, 5),
                WrapContents = false
            };

            var filter = new ComboBox
            {
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            filter.Items.AddRange(new object[]
            {
                "Tất cả lịch sử",
                "Trả đúng hạn",
                "Trả quá hạn"
            });

            filter.SelectedIndex = 0;

            var countLabel = new Label
            {
                AutoSize = true,
                Margin = new Padding(10, 7, 5, 5)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            grid.Columns.Add(CreateColumn(
                nameof(ReturnHistory.HistoryID), "Mã lịch sử"));

            grid.Columns.Add(CreateColumn(
                nameof(ReturnHistory.ReaderName), "Độc giả"));

            grid.Columns.Add(CreateColumn(
                nameof(ReturnHistory.BookTitle), "Tên sách"));

            grid.Columns.Add(CreateColumn(
                nameof(ReturnHistory.ReturnQuantity), "Số lượng trả"));

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ReturnHistory.ReturnDate),
                HeaderText = "Ngày trả",
                Name = "ReturnDate",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy HH:mm:ss"
                }
            });

            grid.Columns.Add(CreateColumn(
                nameof(ReturnHistory.OverdueDays), "Số ngày quá hạn"));

            grid.Columns.Add(CreateColumn(
                nameof(ReturnHistory.ReturnStatus), "Kết quả"));

            void DisplayHistory()
            {
                IEnumerable<ReturnHistory> result = histories;

                if (filter.SelectedIndex == 1)
                {
                    result = result.Where(h => h.OverdueDays == 0);
                }
                else if (filter.SelectedIndex == 2)
                {
                    result = result.Where(h => h.OverdueDays > 0);
                }

                var rows = result.ToList();

                grid.DataSource = null;
                grid.DataSource = rows;

                countLabel.Text = $"Số lần trả: {rows.Count}";
            }

            filter.SelectedIndexChanged += (_, _) => DisplayHistory();

            filterPanel.Controls.Add(new Label
            {
                Text = "Lọc lịch sử:",
                AutoSize = true,
                Margin = new Padding(0, 7, 5, 5)
            });

            filterPanel.Controls.Add(filter);
            filterPanel.Controls.Add(countLabel);

            historyForm.Controls.Add(grid);
            historyForm.Controls.Add(filterPanel);
            historyForm.Controls.Add(title);

            DisplayHistory();

            historyForm.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể tải lịch sử trả sách.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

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
                MessageBox.Show("Trả sách thành công!");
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

    private void CancelBorrow()
    {
        if (_borrowGrid.CurrentRow?.DataBoundItem is not BorrowRow borrow)
        {
            MessageBox.Show("Vui lòng chọn phiếu cần hủy.");
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Bạn có chắc chắn muốn hủy phiếu {borrow.BorrowCode}?",
            "Xác nhận hủy phiếu",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        try
        {
            bool success = _borrowService.CancelBorrow(borrow.BorrowID);

            if (success)
            {
                MessageBox.Show("Hủy phiếu mượn thành công!");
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
        public int OverdueDays { get; set; }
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