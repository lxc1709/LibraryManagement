using System.ComponentModel;
using LibraryManagement.BLL.Services;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class BorrowManagementControl : UserControl
{
    private readonly BorrowService _borrowService = new();
    private readonly ReaderService _readerService = new();
    private readonly BookService _bookService = new();

    private readonly int _accountID;

    private readonly ComboBox _readerCombo = new();
    private readonly ComboBox _bookCombo = new();

    private readonly NumericUpDown _quantity = new()
    {
        Minimum = 1,
        Maximum = 100,
        Value = 1
    };

    private readonly DateTimePicker _dueDate = new()
    {
        Format = DateTimePickerFormat.Short,
        MinDate = DateTime.Today
    };

    private readonly DataGridView _detailGrid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        AutoGenerateColumns = false
    };

    private readonly BindingList<BorrowItem> _items = new();

    public BorrowManagementControl(int accountID)
    {
        if (accountID <= 0)
            throw new ArgumentException("Tài khoản nhân viên không hợp lệ.");

        _accountID = accountID;

        Dock = DockStyle.Fill;

        BuildInterface();
        RefreshData();
    }

    public void RefreshData()
    {
        try
        {
            int selectedReaderID = 0;
            int selectedBookID = 0;

            if (_readerCombo.SelectedItem is Reader oldReader)
                selectedReaderID = oldReader.ReaderID;

            if (_bookCombo.SelectedItem is Book oldBook)
                selectedBookID = oldBook.BookID;

            var readers = _readerService.GetAllReaders()
                .Where(r => r.IsActive)
                .OrderBy(r => r.FullName)
                .ToList();

            var books = _bookService.GetAllBooks()
                .Where(b => b.IsActive && b.AvailableQuantity > 0)
                .OrderBy(b => b.BookName)
                .ToList();

            _readerCombo.DataSource = null;
            _readerCombo.DataSource = readers;
            _readerCombo.DisplayMember = nameof(Reader.FullName);
            _readerCombo.ValueMember = nameof(Reader.ReaderID);

            _bookCombo.DataSource = null;
            _bookCombo.DataSource = books;
            _bookCombo.DisplayMember = nameof(Book.BookName);
            _bookCombo.ValueMember = nameof(Book.BookID);

            if (selectedReaderID > 0)
            {
                int index = readers.FindIndex(
                    r => r.ReaderID == selectedReaderID);

                if (index >= 0)
                    _readerCombo.SelectedIndex = index;
            }

            if (selectedBookID > 0)
            {
                int index = books.FindIndex(
                    b => b.BookID == selectedBookID);

                if (index >= 0)
                    _bookCombo.SelectedIndex = index;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể tải dữ liệu độc giả và sách.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void BuildInterface()
    {
        var title = new Label
        {
            Text = "LẬP PHIẾU MƯỢN SÁCH",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 45,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var inputPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 165,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(5)
        };

        inputPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 15));
        inputPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 35));
        inputPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 15));
        inputPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 35));

        for (int i = 0; i < 3; i++)
        {
            inputPanel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48));
        }

        ConfigureCombo(_readerCombo);
        ConfigureCombo(_bookCombo);

        AddInput(inputPanel, "Độc giả:", _readerCombo, 0, 0);
        AddInput(inputPanel, "Sách:", _bookCombo, 2, 0);
        AddInput(inputPanel, "Số lượng:", _quantity, 0, 1);
        AddInput(inputPanel, "Hạn trả:", _dueDate, 2, 1);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(4),
            WrapContents = false
        };

        var addButton = CreateButton("Thêm sách");
        var removeButton = CreateButton("Bỏ sách");
        var createButton = CreateButton("Lập phiếu");
        var refreshButton = CreateButton("Tải lại dữ liệu");
        var clearButton = CreateButton("Làm mới phiếu");

        addButton.Click += (_, _) => AddBook();
        removeButton.Click += (_, _) => RemoveBook();
        createButton.Click += (_, _) => CreateBorrow();
        refreshButton.Click += (_, _) => RefreshData();
        clearButton.Click += (_, _) => ClearForm();

        buttonPanel.Controls.AddRange(new Control[]
        {
            addButton,
            removeButton,
            createButton,
            refreshButton,
            clearButton
        });

        var detailTitle = new Label
        {
            Text = "DANH SÁCH SÁCH TRONG PHIẾU",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 35,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _detailGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BorrowItem.BookID),
            HeaderText = "Mã sách",
            Name = "BookID"
        });

        _detailGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BorrowItem.BookName),
            HeaderText = "Tên sách",
            Name = "BookName"
        });

        _detailGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BorrowItem.Quantity),
            HeaderText = "Số lượng mượn",
            Name = "Quantity"
        });

        _detailGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BorrowItem.AvailableQuantity),
            HeaderText = "Số lượng hiện có",
            Name = "AvailableQuantity"
        });

        _detailGrid.DataSource = _items;

        Controls.Add(_detailGrid);
        Controls.Add(detailTitle);
        Controls.Add(buttonPanel);
        Controls.Add(inputPanel);
        Controls.Add(title);
    }

    private void ConfigureCombo(ComboBox combo)
    {
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        combo.Dock = DockStyle.Fill;
        combo.Margin = new Padding(4, 6, 10, 6);
    }

    private void AddInput(
        TableLayoutPanel panel,
        string label,
        Control input,
        int column,
        int row)
    {
        var labelControl = new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            Margin = new Padding(4, 13, 4, 4)
        };

        input.Dock = DockStyle.None;
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right |
                       AnchorStyles.Top;
        input.Height = 28;
        input.Margin = new Padding(4, 7, 10, 4);

        panel.Controls.Add(labelControl, column, row);
        panel.Controls.Add(input, column + 1, row);
    }

    private Button CreateButton(string text)
    {
        return new Button
        {
            Text = text,
            Width = 125,
            Height = 30,
            Margin = new Padding(5, 2, 5, 2)
        };
    }

    private void AddBook()
    {
        if (_bookCombo.SelectedItem is not Book book)
        {
            MessageBox.Show("Vui lòng chọn sách.");
            return;
        }

        int quantity = (int)_quantity.Value;

        if (quantity > book.AvailableQuantity)
        {
            MessageBox.Show(
                $"Sách chỉ còn {book.AvailableQuantity} cuốn.");
            return;
        }

        var existing = _items.FirstOrDefault(
            x => x.BookID == book.BookID);

        if (existing != null)
        {
            MessageBox.Show(
                "Sách này đã có trong phiếu. Vui lòng bỏ sách cũ " +
                "nếu muốn thay đổi số lượng.");
            return;
        }

        _items.Add(new BorrowItem
        {
            BookID = book.BookID,
            BookName = book.BookName,
            Quantity = quantity,
            AvailableQuantity = book.AvailableQuantity
        });
    }

    private void RemoveBook()
    {
        if (_detailGrid.CurrentRow?.DataBoundItem is not BorrowItem item)
        {
            MessageBox.Show("Vui lòng chọn sách cần bỏ.");
            return;
        }

        _items.Remove(item);
    }

    private void CreateBorrow()
    {
        if (_readerCombo.SelectedItem is not Reader reader)
        {
            MessageBox.Show("Vui lòng chọn độc giả.");
            return;
        }

        if (_items.Count == 0)
        {
            MessageBox.Show("Vui lòng thêm ít nhất một cuốn sách.");
            return;
        }

        try
        {
            var details = _items.Select(item => new BorrowDetail
            {
                BookID = item.BookID,
                Quantity = item.Quantity
            }).ToList();

            var borrow = new Borrow
            {
                ReaderID = reader.ReaderID,
                AccountID = _accountID,
                BorrowDate = DateTime.Today,
                DueDate = _dueDate.Value.Date,
                Status = BorrowStatus.Borrowing,
                Details = details
            };

            DialogResult result = MessageBox.Show(
                $"Độc giả: {reader.FullName}\n" +
                $"Số đầu sách: {_items.Count}\n" +
                $"Hạn trả: {_dueDate.Value:dd/MM/yyyy}\n\n" +
                "Bạn có chắc chắn muốn lập phiếu mượn?",
                "Xác nhận lập phiếu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int borrowID = _borrowService.CreateBorrow(borrow);

            MessageBox.Show(
                $"Lập phiếu mượn thành công!\n" +
                $"Mã phiếu: PM{borrowID:D4}",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _items.Clear();
            _quantity.Value = 1;
            _dueDate.Value = DateTime.Today.AddDays(14);

            RefreshData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể lập phiếu mượn.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            RefreshData();
        }
    }

    private void ClearForm()
    {
        _items.Clear();
        _quantity.Value = 1;
        _dueDate.Value = DateTime.Today.AddDays(14);
        RefreshData();
    }

    private class BorrowItem
    {
        public int BookID { get; set; }

        public string BookName { get; set; } = "";

        public int Quantity { get; set; }

        public int AvailableQuantity { get; set; }
    }
}