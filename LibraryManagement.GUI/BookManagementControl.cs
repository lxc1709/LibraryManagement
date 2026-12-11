using System.Data;
using System.Globalization;
using LibraryManagement.BLL;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class BookManagementControl : UserControl
{
    private readonly BookService _service = new();
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    private readonly TextBox _name = new() { Width = 230, MaxLength = 200 };
    private readonly ComboBox _author = NewComboBox();
    private readonly ComboBox _category = NewComboBox();
    private readonly ComboBox _publisher = NewComboBox();
    private readonly TextBox _year = new() { Width = 90, MaxLength = 4 };
    private readonly TextBox _price = new() { Width = 120, Text = "0" };
    private readonly TextBox _quantity = new() { Width = 90, Text = "0" };
    private readonly TextBox _search = new() { Width = 230, MaxLength = 200 };

    private readonly Button _toggleButton =
        new() { Text = "Ngừng hoạt động", AutoSize = true };

    private readonly Button _deleteButton =
        new() { Text = "Xóa vĩnh viễn", AutoSize = true };

    private int _selectedId;
    private bool _selectedIsActive;

    public event EventHandler? ManageAuthorsRequested;
    public event EventHandler? ManageCategoriesRequested;

    public BookManagementControl()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var fields = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            Padding = new Padding(2)
        };

        AddField(fields, "Tên sách", _name, 68);
        AddField(fields, "Tác giả", _author, 52);

        var manageAuthorsButton = new Button
        {
            Text = "Quản lý tác giả",
            AutoSize = true
        };

        manageAuthorsButton.Click += (_, _) =>
            ManageAuthorsRequested?.Invoke(this, EventArgs.Empty);

        fields.Controls.Add(manageAuthorsButton);

        AddField(fields, "Thể loại", _category, 60);

        var manageCategoriesButton = new Button
        {
            Text = "Quản lý thể loại",
            AutoSize = true
        };

        manageCategoriesButton.Click += (_, _) =>
            ManageCategoriesRequested?.Invoke(this, EventArgs.Empty);

        fields.Controls.Add(manageCategoriesButton);

        AddField(fields, "Nhà XB", _publisher, 60);
        AddField(fields, "Năm XB", _year, 55);
        AddField(fields, "Giá", _price, 35);
        AddField(fields, "Số lượng", _quantity, 65);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            AutoScroll = true
        };

        var addButton = new Button
        {
            Text = "Thêm sách",
            AutoSize = true
        };

        var updateButton = new Button
        {
            Text = "Sửa sách",
            AutoSize = true
        };

        var clearButton = new Button
        {
            Text = "Làm mới",
            AutoSize = true
        };

        var refreshButton = new Button
        {
            Text = "Tải lại",
            AutoSize = true
        };

        addButton.Click += (_, _) => Save(isUpdate: false);
        updateButton.Click += (_, _) => Save(isUpdate: true);

        _toggleButton.Click += ToggleActive;
        _deleteButton.Click += DeleteBook;

        clearButton.Click += (_, _) => ClearForm();

        refreshButton.Click += (_, _) =>
        {
            RefreshLookups();
            LoadBooks();
        };

        actions.Controls.AddRange(new Control[]
        {
            addButton,
            updateButton,
            _toggleButton,
            _deleteButton,
            clearButton,
            refreshButton
        });

        var searchBox = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false
        };

        searchBox.Controls.Add(new Label
        {
            Text = "Tìm sách",
            AutoSize = true,
            Margin = new Padding(4, 8, 6, 4)
        });

        searchBox.Controls.Add(_search);

        var searchButton = new Button
        {
            Text = "Tìm",
            AutoSize = true
        };

        searchButton.Click += (_, _) => LoadBooks();
        searchBox.Controls.Add(searchButton);

        _search.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadBooks();
            }
        };

        var commandRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };

        commandRow.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 60));

        commandRow.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 40));

        commandRow.Controls.Add(actions, 0, 0);
        commandRow.Controls.Add(searchBox, 1, 0);

        layout.Controls.Add(fields, 0, 0);
        layout.Controls.Add(commandRow, 0, 1);
        layout.Controls.Add(_grid, 0, 2);

        Controls.Add(layout);

        _grid.CellClick += SelectRow;

        Load += (_, _) =>
        {
            LoadLookups();
            LoadBooks();
        };
    }

    private static ComboBox NewComboBox() => new()
    {
        Width = 190,
        DropDownStyle = ComboBoxStyle.DropDownList,
        DisplayMember = "DisplayName"
    };

    private static void AddField(
        FlowLayoutPanel panel,
        string label,
        Control input,
        int labelWidth)
    {
        panel.Controls.Add(new Label
        {
            Text = label,
            Width = labelWidth,
            Height = 28,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(4, 4, 2, 4)
        });

        panel.Controls.Add(input);
    }

    private void LoadLookups(
        int authorId = 0,
        int categoryId = 0,
        int publisherId = 0)
    {
        try
        {
            BindLookup(
                _author,
                _service.GetAuthors(authorId),
                "AuthorID");

            BindLookup(
                _category,
                _service.GetCategories(categoryId),
                "CategoryID");

            BindLookup(
                _publisher,
                _service.GetPublishers(publisherId),
                "PublisherID");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không tải được danh mục tác giả, thể loại hoặc nhà xuất bản. " +
                $"Kiểm tra các bảng TacGia, TheLoai và NhaXuatBan.\n\n{ex.Message}",
                "Lỗi CSDL",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    public void RefreshLookups()
    {
        int authorId = CurrentLookupID(_author);
        int categoryId = CurrentLookupID(_category);
        int publisherId = CurrentLookupID(_publisher);

        LoadLookups(authorId, categoryId, publisherId);

        if (authorId > 0)
            _author.SelectedValue = authorId;

        if (categoryId > 0)
            _category.SelectedValue = categoryId;

        if (publisherId > 0)
            _publisher.SelectedValue = publisherId;
    }

    private int CurrentLookupID(ComboBox combo)
    {
        if (_selectedId <= 0 ||
            combo.SelectedValue is null ||
            combo.SelectedValue == DBNull.Value)
            return 0;

        return Convert.ToInt32(combo.SelectedValue);
    }

    private static void BindLookup(
        ComboBox combo,
        DataTable data,
        string valueMember)
    {
        combo.DataSource = data;
        combo.ValueMember = valueMember;
        combo.DisplayMember = "DisplayName";
    }

    private void LoadBooks()
    {
        try
        {
            _grid.DataSource = _service.GetAll(_search.Text);

            SetHeader("BookID", "Mã sách");
            SetHeader("BookName", "Tên sách");
            SetHeader("AuthorName", "Tác giả");
            SetHeader("CategoryName", "Thể loại");
            SetHeader("PublisherName", "Nhà xuất bản");
            SetHeader("PublishYear", "Năm XB");
            SetHeader("Price", "Giá tiền");
            SetHeader("TotalQuantity", "Tổng SL");
            SetHeader("AvailableQuantity", "Còn lại");
            SetHeader("IsActive", "Đang hoạt động");

            if (_grid.Columns.Contains("Price"))
                _grid.Columns["Price"].DefaultCellStyle.Format = "N2";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không tải được danh sách sách. Kiểm tra bảng Sach và các khóa ngoại.\n\n{ex.Message}",
                "Lỗi CSDL",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void SetHeader(string column, string header)
    {
        if (_grid.Columns.Contains(column))
            _grid.Columns[column].HeaderText = header;
    }

    private void Save(bool isUpdate)
    {
        try
        {
            Book book = ReadBook();

            if (isUpdate)
                _service.Update(book);
            else
                _service.Add(book);

            ClearForm();
            LoadLookups();
            LoadBooks();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể lưu sách",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private Book ReadBook()
    {
        int? year = null;

        if (!string.IsNullOrWhiteSpace(_year.Text))
        {
            if (!int.TryParse(_year.Text.Trim(), out int parsedYear))
                throw new ArgumentException(
                    "Năm xuất bản phải là số nguyên hoặc để trống.");

            year = parsedYear;
        }

        if (!decimal.TryParse(
            _price.Text.Trim(),
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal price))
        {
            throw new ArgumentException("Giá tiền không hợp lệ.");
        }

        if (!int.TryParse(_quantity.Text.Trim(), out int quantity))
            throw new ArgumentException(
                "Tổng số lượng phải là số nguyên không âm.");

        return new Book
        {
            BookID = _selectedId,
            BookName = _name.Text,
            AuthorID = SelectedID(_author, "tác giả"),
            CategoryID = SelectedID(_category, "thể loại"),
            PublisherID = SelectedID(_publisher, "nhà xuất bản"),
            PublishYear = year,
            Price = price,
            TotalQuantity = quantity
        };
    }

    private static int SelectedID(
        ComboBox combo,
        string fieldName)
    {
        if (combo.SelectedValue is null ||
            combo.SelectedValue == DBNull.Value)
        {
            throw new ArgumentException(
                $"Danh sách {fieldName} đang trống; hãy thêm dữ liệu trước.");
        }

        return Convert.ToInt32(combo.SelectedValue);
    }

    private void ToggleActive(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show(
                "Hãy chọn sách trong danh sách.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        string action = _selectedIsActive
            ? "ngừng hoạt động"
            : "kích hoạt lại";

        if (MessageBox.Show(
            $"Bạn muốn {action} sách này?",
            "Xác nhận",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _service.SetActive(_selectedId, !_selectedIsActive);

            ClearForm();
            LoadLookups();
            LoadBooks();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể cập nhật trạng thái",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // Xóa vĩnh viễn sách
    private void DeleteBook(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show(
                "Hãy chọn sách trong danh sách cần xóa.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        string bookName = _name.Text.Trim();

        DialogResult result = MessageBox.Show(
            $"Bạn có chắc chắn muốn XÓA VĨNH VIỄN sách '{bookName}' " +
            $"(mã sách: {_selectedId}) không?\n\n" +
            "Thao tác này không thể hoàn tác. " +
            "Sách đã có lịch sử mượn sẽ không được phép xóa.",
            "Xác nhận xóa vĩnh viễn",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        try
        {
            _service.Delete(_selectedId);

            MessageBox.Show(
                "Đã xóa sách khỏi cơ sở dữ liệu.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            LoadBooks();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể xóa sách",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void SelectRow(
        object? sender,
        DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        DataGridViewRow row = _grid.Rows[e.RowIndex];

        _selectedId = Convert.ToInt32(row.Cells["BookID"].Value);

        int authorId = Convert.ToInt32(row.Cells["AuthorID"].Value);
        int categoryId = Convert.ToInt32(row.Cells["CategoryID"].Value);
        int publisherId = Convert.ToInt32(row.Cells["PublisherID"].Value);

        LoadLookups(authorId, categoryId, publisherId);

        _author.SelectedValue = authorId;
        _category.SelectedValue = categoryId;
        _publisher.SelectedValue = publisherId;

        _name.Text =
            Convert.ToString(row.Cells["BookName"].Value) ?? "";

        _year.Text =
            row.Cells["PublishYear"].Value == DBNull.Value
                ? ""
                : Convert.ToString(row.Cells["PublishYear"].Value) ?? "";

        _price.Text =
            Convert.ToDecimal(row.Cells["Price"].Value)
                .ToString(CultureInfo.CurrentCulture);

        _quantity.Text =
            Convert.ToString(row.Cells["TotalQuantity"].Value) ?? "0";

        _selectedIsActive =
            Convert.ToBoolean(row.Cells["IsActive"].Value);

        _toggleButton.Text = _selectedIsActive
            ? "Ngừng hoạt động"
            : "Kích hoạt lại";
    }

    private void ClearForm()
    {
        _selectedId = 0;
        _selectedIsActive = false;

        _name.Clear();
        _year.Clear();
        _price.Text = "0";
        _quantity.Text = "0";

        _toggleButton.Text = "Ngừng hoạt động";

        _grid.ClearSelection();

        _author.SelectedIndex =
            _author.Items.Count > 0 ? 0 : -1;

        _category.SelectedIndex =
            _category.Items.Count > 0 ? 0 : -1;

        _publisher.SelectedIndex =
            _publisher.Items.Count > 0 ? 0 : -1;
    }
}