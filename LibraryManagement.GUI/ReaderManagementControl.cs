using LibraryManagement.BLL.Services;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class ReaderManagementControl : UserControl
{
    private readonly ReaderService _readerService = new();

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White
    };

    private readonly TextBox _name = new();
    private readonly TextBox _phone = new();
    private readonly TextBox _email = new();
    private readonly TextBox _address = new();
    private readonly TextBox _search = new();

    private readonly ComboBox _gender = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly DateTimePicker _dob = new()
    {
        Format = DateTimePickerFormat.Short,
        ShowCheckBox = true,
        Checked = false
    };

    private int _selectedReaderId;

    public ReaderManagementControl()
    {
        BuildInterface();
        LoadReaders();
    }

    private void BuildInterface()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(12);

        var title = new Label
        {
            Text = "QUẢN LÝ ĐỘC GIẢ",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Top,
            Height = 38
        };

        var inputPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 190,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(5)
        };

        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        for (int i = 0; i < 3; i++)
        {
            inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        }

        for (int i = 0; i < 4; i++)
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        for (int i = 0; i < 3; i++)
            inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        AddInput(inputPanel, "Họ và tên:", _name, 0, 0);
        AddInput(inputPanel, "Ngày sinh:", _dob, 2, 0);

        AddInput(inputPanel, "Giới tính:", _gender, 0, 1);
        AddInput(inputPanel, "Điện thoại:", _phone, 2, 1);

        AddInput(inputPanel, "Email:", _email, 0, 2);
        AddInput(inputPanel, "Địa chỉ:", _address, 2, 2);

        _gender.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 45,
            Padding = new Padding(4),
            WrapContents = false
        };

        var addButton = CreateButton("Thêm");
        var updateButton = CreateButton("Sửa");
        var deactivateButton = CreateButton("Ngừng hoạt động");
        var deleteButton = CreateButton("Xóa vĩnh viễn");
        var clearButton = CreateButton("Làm mới");
        var activateButton = CreateButton("Kích hoạt lại");

        addButton.Click += (_, _) => SaveReader(false);
        updateButton.Click += (_, _) => SaveReader(true);
        deactivateButton.Click += (_, _) => DeactivateReader();
        deleteButton.Click += (_, _) => DeleteReader();
        clearButton.Click += (_, _) => ClearForm();
        activateButton.Click += (_, _) => ActivateReader();

        buttonPanel.Controls.AddRange(new Control[]
        {
            addButton,
            updateButton,
            deactivateButton,
            deleteButton,
            activateButton,
            clearButton
        });

        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 45,
            Padding = new Padding(4),
            WrapContents = false
        };

        var searchLabel = new Label
        {
            Text = "Tìm độc giả:",
            AutoSize = true,
            Margin = new Padding(5, 8, 8, 4)
        };

        _search.Width = 250;

        var searchButton = CreateButton("Tìm kiếm");
        var refreshButton = CreateButton("Tải lại");

        searchButton.Click += (_, _) => LoadReaders();

        refreshButton.Click += (_, _) =>
        {
            _search.Clear();
            LoadReaders();
        };

        searchPanel.Controls.AddRange(new Control[]
        {
            searchLabel,
            _search,
            searchButton,
            refreshButton
        });

        _grid.CellClick += Grid_CellClick;

        Controls.Add(_grid);
        Controls.Add(searchPanel);
        Controls.Add(buttonPanel);
        Controls.Add(inputPanel);
        Controls.Add(title);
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
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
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
            Width = 115,
            Height = 30,
            Margin = new Padding(5, 2, 5, 2)
        };
    }

    private Reader GetReaderFromForm()
    {
        return new Reader
        {
            ReaderID = _selectedReaderId,
            FullName = _name.Text.Trim(),

            DateOfBirth = _dob.Checked
                ? _dob.Value.Date
                : null,

            Gender = string.IsNullOrWhiteSpace(_gender.Text)
                ? null
                : _gender.Text,

            Phone = string.IsNullOrWhiteSpace(_phone.Text)
                ? null
                : _phone.Text.Trim(),

            Email = string.IsNullOrWhiteSpace(_email.Text)
                ? null
                : _email.Text.Trim(),

            Address = string.IsNullOrWhiteSpace(_address.Text)
                ? null
                : _address.Text.Trim()
        };
    }

    // Thêm và sửa độc giả
    private void SaveReader(bool isUpdate)
    {
        try
        {
            if (isUpdate && _selectedReaderId <= 0)
            {
                MessageBox.Show("Hãy chọn độc giả cần sửa.");
                return;
            }

            Reader reader = GetReaderFromForm();

            if (isUpdate)
            {
                _readerService.UpdateReader(reader);
                MessageBox.Show("Cập nhật độc giả thành công.");
            }
            else
            {
                int newId = _readerService.AddReader(reader);

                MessageBox.Show(
                    $"Thêm độc giả thành công!\nMã độc giả: DG{newId:D4}");
            }

            LoadReaders();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // Ngừng hoạt động độc giả
    private void DeactivateReader()
    {
        if (_selectedReaderId <= 0)
        {
            MessageBox.Show("Hãy chọn độc giả cần ngừng hoạt động.");
            return;
        }

        DialogResult result = MessageBox.Show(
            "Bạn có chắc chắn muốn ngừng hoạt động độc giả này?",
            "Xác nhận",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        try
        {
            _readerService.DeactivateReader(_selectedReaderId);

            MessageBox.Show("Đã ngừng hoạt động độc giả.");

            LoadReaders();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi");
        }
    }

    // Xóa vĩnh viễn độc giả
    private void DeleteReader()
    {
        if (_selectedReaderId <= 0)
        {
            MessageBox.Show("Vui lòng chọn độc giả cần xóa.");
            return;
        }

        DialogResult result = MessageBox.Show(
            "Bạn có chắc chắn muốn xóa vĩnh viễn độc giả này?\n\n" +
            "Thao tác này không thể hoàn tác.",
            "Xác nhận xóa độc giả",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        try
        {
            bool success = _readerService.DeleteReader(_selectedReaderId);

            if (success)
            {
                MessageBox.Show(
                    "Xóa độc giả thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadReaders();
                ClearForm();
            }
            else
            {
                MessageBox.Show(
                    "Không thể xóa độc giả này!\n\n" +
                    "Nguyên nhân có thể là:\n" +
                    "- Độc giả đã phát sinh lịch sử mượn sách.\n" +
                    "- Độc giả đã liên kết với tài khoản.\n\n" +
                    "Bạn có thể sử dụng chức năng Ngừng hoạt động.",
                    "Không thể xóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể xóa độc giả.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Tải danh sách độc giả
    private void LoadReaders()
    {
        try
        {
            var readers = string.IsNullOrWhiteSpace(_search.Text)
                ? _readerService.GetAllReaders()
                : _readerService.SearchReaders(_search.Text.Trim());

            _grid.DataSource = null;

            _grid.DataSource = readers.Select(r => new
            {
                r.ReaderID,
                r.ReaderCode,
                r.FullName,
                r.DateOfBirth,
                r.Gender,
                r.Phone,
                r.Email,
                r.Address,
                r.RegisterDate,
                TrangThai = r.IsActive
                    ? "Đang hoạt động"
                    : "Ngừng hoạt động"
            }).ToList();

            _grid.Columns[nameof(Reader.ReaderID)].HeaderText = "Mã hệ thống";
            _grid.Columns[nameof(Reader.ReaderCode)].HeaderText = "Mã độc giả";
            _grid.Columns[nameof(Reader.FullName)].HeaderText = "Họ và tên";
            _grid.Columns[nameof(Reader.DateOfBirth)].HeaderText = "Ngày sinh";
            _grid.Columns[nameof(Reader.Gender)].HeaderText = "Giới tính";
            _grid.Columns[nameof(Reader.Phone)].HeaderText = "Điện thoại";
            _grid.Columns[nameof(Reader.Email)].HeaderText = "Email";
            _grid.Columns[nameof(Reader.Address)].HeaderText = "Địa chỉ";
            _grid.Columns[nameof(Reader.RegisterDate)].HeaderText = "Ngày đăng ký";
            _grid.Columns["TrangThai"].HeaderText = "Trạng thái";

            _grid.Columns[nameof(Reader.ReaderID)].Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể tải danh sách độc giả.\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Chọn độc giả trên bảng
    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        var row = _grid.Rows[e.RowIndex];

        _selectedReaderId = Convert.ToInt32(
            row.Cells[nameof(Reader.ReaderID)].Value);

        _name.Text = row.Cells[nameof(Reader.FullName)].Value?.ToString();
        _phone.Text = row.Cells[nameof(Reader.Phone)].Value?.ToString();
        _email.Text = row.Cells[nameof(Reader.Email)].Value?.ToString();
        _address.Text = row.Cells[nameof(Reader.Address)].Value?.ToString();

        string gender =
            row.Cells[nameof(Reader.Gender)].Value?.ToString() ?? "";

        _gender.SelectedItem = gender;

        object? birthDate =
            row.Cells[nameof(Reader.DateOfBirth)].Value;

        if (birthDate != null && birthDate != DBNull.Value)
        {
            _dob.Value = Convert.ToDateTime(birthDate);
            _dob.Checked = true;
        }
        else
        {
            _dob.Checked = false;
        }
    }

    // Làm mới biểu mẫu
    private void ClearForm()
    {
        _selectedReaderId = 0;

        _name.Clear();
        _phone.Clear();
        _email.Clear();
        _address.Clear();

        _gender.SelectedIndex = -1;
        _dob.Checked = false;

        _grid.ClearSelection();
    }

    // Kích hoạt lại độc giả
    private void ActivateReader()
    {
        if (_selectedReaderId <= 0)
        {
            MessageBox.Show("Hãy chọn độc giả cần kích hoạt lại.");
            return;
        }

        try
        {
            _readerService.ActivateReader(_selectedReaderId);

            MessageBox.Show("Đã kích hoạt lại độc giả.");

            LoadReaders();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi");
        }
    }
}