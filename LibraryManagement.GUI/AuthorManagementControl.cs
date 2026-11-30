using System.Data;
using LibraryManagement.BLL;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class AuthorManagementControl : UserControl
{
    private readonly AuthorService _service = new();
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };
    private readonly TextBox _name = new() { Width = 240, MaxLength = 100 };
    private readonly TextBox _description = new() { Width = 360, Height = 54, Multiline = true, MaxLength = 500 };
    private readonly TextBox _search = new() { Width = 240, MaxLength = 100 };
    private readonly Button _toggleButton = new() { Text = "Ngừng hoạt động", AutoSize = true };
    private int _selectedId;
    private bool _selectedIsActive;

    public AuthorManagementControl()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var fields = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            Padding = new Padding(2)
        };
        AddField(fields, "Tên tác giả", _name, 86);
        AddField(fields, "Mô tả", _description, 55);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var addButton = new Button { Text = "Thêm", AutoSize = true };
        var updateButton = new Button { Text = "Sửa", AutoSize = true };
        var clearButton = new Button { Text = "Làm mới", AutoSize = true };
        var refreshButton = new Button { Text = "Tải lại", AutoSize = true };
        addButton.Click += (_, _) => Save(isUpdate: false);
        updateButton.Click += (_, _) => Save(isUpdate: true);
        _toggleButton.Click += ToggleActive;
        clearButton.Click += (_, _) => ClearForm();
        refreshButton.Click += (_, _) => LoadAuthors();
        actions.Controls.AddRange(new Control[] { addButton, updateButton, _toggleButton, clearButton, refreshButton });

        var searchBox = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        searchBox.Controls.Add(new Label { Text = "Tìm tác giả", AutoSize = true, Margin = new Padding(4, 8, 6, 4) });
        searchBox.Controls.Add(_search);
        var searchButton = new Button { Text = "Tìm", AutoSize = true };
        searchButton.Click += (_, _) => LoadAuthors();
        searchBox.Controls.Add(searchButton);
        _search.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadAuthors();
            }
        };

        var commandRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        commandRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        commandRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        commandRow.Controls.Add(actions, 0, 0);
        commandRow.Controls.Add(searchBox, 1, 0);

        layout.Controls.Add(fields, 0, 0);
        layout.Controls.Add(commandRow, 0, 1);
        layout.Controls.Add(_grid, 0, 2);
        Controls.Add(layout);

        _grid.CellClick += SelectRow;
        Load += (_, _) => LoadAuthors();
    }

    private static void AddField(FlowLayoutPanel panel, string label, Control input, int labelWidth)
    {
        panel.Controls.Add(new Label { Text = label, Width = labelWidth, Height = 28, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(4, 4, 2, 4) });
        panel.Controls.Add(input);
    }

    private void LoadAuthors()
    {
        try
        {
            _grid.DataSource = _service.GetAll(_search.Text);
            if (_grid.Columns.Contains("AuthorID"))
                _grid.Columns["AuthorID"].HeaderText = "Mã tác giả";
            if (_grid.Columns.Contains("AuthorName"))
                _grid.Columns["AuthorName"].HeaderText = "Tên tác giả";
            if (_grid.Columns.Contains("Description"))
                _grid.Columns["Description"].HeaderText = "Mô tả";
            if (_grid.Columns.Contains("IsActive"))
            {
                _grid.Columns["IsActive"].HeaderText = "Đang hoạt động";
                _grid.Columns["IsActive"].FillWeight = 70;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không tải được danh sách tác giả. Kiểm tra kết nối và bảng TacGia.\n\n{ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Save(bool isUpdate)
    {
        try
        {
            var author = new Author
            {
                AuthorID = _selectedId,
                AuthorName = _name.Text,
                Description = _description.Text
            };

            if (isUpdate)
                _service.Update(author);
            else
                _service.Add(author);

            ClearForm();
            LoadAuthors();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể lưu tác giả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ToggleActive(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Hãy chọn tác giả trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string action = _selectedIsActive ? "ngừng hoạt động" : "kích hoạt lại";
        if (MessageBox.Show($"Bạn muốn {action} tác giả này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _service.SetActive(_selectedId, !_selectedIsActive);
            ClearForm();
            LoadAuthors();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể cập nhật trạng thái", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SelectRow(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        DataGridViewRow row = _grid.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["AuthorID"].Value);
        _name.Text = Convert.ToString(row.Cells["AuthorName"].Value) ?? "";
        _description.Text = Convert.ToString(row.Cells["Description"].Value) ?? "";
        _selectedIsActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
        _toggleButton.Text = _selectedIsActive ? "Ngừng hoạt động" : "Kích hoạt lại";
    }

    private void ClearForm()
    {
        _selectedId = 0;
        _selectedIsActive = false;
        _name.Clear();
        _description.Clear();
        _toggleButton.Text = "Ngừng hoạt động";
        _grid.ClearSelection();
    }
}
