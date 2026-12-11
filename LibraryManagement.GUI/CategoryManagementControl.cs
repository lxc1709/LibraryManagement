using System;
using System.Data;
using System.Windows.Forms;
using LibraryManagement.BLL;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class CategoryManagementControl : UserControl
{
    private readonly CategoryService _service = new();

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    private readonly TextBox _name = new()
    {
        Width = 240,
        MaxLength = 100
    };

    private readonly TextBox _description = new()
    {
        Width = 360,
        Height = 54,
        Multiline = true,
        MaxLength = 500
    };

    private readonly TextBox _search = new()
    {
        Width = 240,
        MaxLength = 100
    };

    private readonly Button _toggleButton = new()
    {
        Text = "Ngừng hoạt động",
        AutoSize = true
    };

    private int _selectedId;
    private bool _selectedIsActive;

    public CategoryManagementControl()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Khu vực nhập thông tin
        var fields = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            Padding = new Padding(2)
        };

        AddField(fields, "Tên thể loại", _name, 86);
        AddField(fields, "Mô tả", _description, 55);

        // Hàng nút chức năng
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = false,
            Padding = new Padding(2)
        };

        var addButton = new Button
        {
            Text = "Thêm",
            AutoSize = true
        };

        var updateButton = new Button
        {
            Text = "Sửa",
            AutoSize = true
        };

        var deleteButton = new Button
        {
            Text = "Xóa vĩnh viễn",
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

        addButton.Click += (_, _) => Save(false);
        updateButton.Click += (_, _) => Save(true);
        deleteButton.Click += DeleteCategory;
        _toggleButton.Click += ToggleActive;
        clearButton.Click += (_, _) => ClearForm();
        refreshButton.Click += (_, _) => LoadCategories();

        actions.Controls.AddRange(new Control[]
        {
            addButton,
            updateButton,
            deleteButton,
            _toggleButton,
            clearButton,
            refreshButton
        });

        // Hàng tìm kiếm riêng
        var searchBox = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            Padding = new Padding(2)
        };

        searchBox.Controls.Add(new Label
        {
            Text = "Tìm thể loại:",
            AutoSize = true,
            Margin = new Padding(4, 8, 6, 4)
        });

        searchBox.Controls.Add(_search);

        var searchButton = new Button
        {
            Text = "Tìm",
            AutoSize = true
        };

        searchButton.Click += (_, _) => LoadCategories();
        searchBox.Controls.Add(searchButton);

        _search.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadCategories();
            }
        };

        // Ghép giao diện
        layout.Controls.Add(fields, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(searchBox, 0, 2);
        layout.Controls.Add(_grid, 0, 3);

        Controls.Add(layout);

        _grid.CellClick += SelectRow;

        Load += (_, _) => LoadCategories();
    }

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

    private void LoadCategories()
    {
        try
        {
            _grid.DataSource = _service.GetAll(_search.Text);

            SetHeader("CategoryID", "Mã thể loại");
            SetHeader("CategoryName", "Tên thể loại");
            SetHeader("Description", "Mô tả");
            SetHeader("IsActive", "Đang hoạt động");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không tải được danh sách thể loại.\n\n" + ex.Message,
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
            var category = new Category
            {
                CategoryID = _selectedId,
                CategoryName = _name.Text,
                Description = _description.Text
            };

            if (isUpdate)
                _service.Update(category);
            else
                _service.Add(category);

            MessageBox.Show(
                isUpdate
                    ? "Cập nhật thể loại thành công!"
                    : "Thêm thể loại thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            LoadCategories();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể lưu thể loại",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void SelectRow(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        DataGridViewRow row = _grid.Rows[e.RowIndex];

        _selectedId = Convert.ToInt32(row.Cells["CategoryID"].Value);

        _name.Text = Convert.ToString(
            row.Cells["CategoryName"].Value) ?? "";

        _description.Text = row.Cells["Description"].Value == DBNull.Value
            ? ""
            : Convert.ToString(row.Cells["Description"].Value) ?? "";

        _selectedIsActive = Convert.ToBoolean(
            row.Cells["IsActive"].Value);

        _toggleButton.Text = _selectedIsActive
            ? "Ngừng hoạt động"
            : "Kích hoạt lại";
    }

    private void DeleteCategory(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show(
                "Hãy chọn thể loại cần xóa trong danh sách.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(
            "Bạn có chắc chắn muốn xóa vĩnh viễn thể loại này?\n\n" +
            "Thao tác không thể hoàn tác. Nếu thể loại đã được sử dụng trong sách, hệ thống sẽ từ chối xóa.",
            "Xác nhận xóa thể loại",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _service.Delete(_selectedId);

            MessageBox.Show(
                "Xóa thể loại thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            LoadCategories();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể xóa thể loại",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void ToggleActive(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show(
                "Hãy chọn thể loại cần cập nhật.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        string action = _selectedIsActive
            ? "ngừng hoạt động"
            : "kích hoạt lại";

        if (MessageBox.Show(
            $"Bạn muốn {action} thể loại này?",
            "Xác nhận",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _service.SetActive(_selectedId, !_selectedIsActive);

            ClearForm();
            LoadCategories();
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