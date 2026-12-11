using System;
using System.Windows.Forms;
using LibraryManagement.BLL;
using LibraryManagement.Models;

namespace LibraryManagement.GUI;

public class PublisherManagementControl : UserControl
{
    private readonly PublisherService _service = new();

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false
    };

    private readonly TextBox _name = new()
    {
        Width = 240,
        MaxLength = 150
    };

    private readonly TextBox _address = new()
    {
        Width = 300,
        MaxLength = 250
    };

    private readonly TextBox _phone = new()
    {
        Width = 180,
        MaxLength = 20
    };

    private readonly TextBox _search = new()
    {
        Width = 240
    };

    private readonly Button _toggleButton = new()
    {
        Text = "Ngừng hoạt động",
        AutoSize = true
    };

    private int _selectedId;
    private bool _selectedIsActive;

    public PublisherManagementControl()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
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

        AddField(fields, "Tên NXB:", _name, 80);
        AddField(fields, "Địa chỉ:", _address, 65);
        AddField(fields, "Điện thoại:", _phone, 80);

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
        deleteButton.Click += DeletePublisher;
        _toggleButton.Click += ToggleActive;
        clearButton.Click += (_, _) => ClearForm();
        refreshButton.Click += (_, _) => LoadPublishers();

        actions.Controls.AddRange(new Control[]
        {
            addButton,
            updateButton,
            deleteButton,
            _toggleButton,
            clearButton,
            refreshButton
        });

        // Hàng tìm kiếm
        var searchBox = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            Padding = new Padding(2)
        };

        searchBox.Controls.Add(new Label
        {
            Text = "Tìm nhà xuất bản:",
            AutoSize = true,
            Margin = new Padding(4, 8, 6, 4)
        });

        searchBox.Controls.Add(_search);

        var searchButton = new Button
        {
            Text = "Tìm",
            AutoSize = true
        };

        searchButton.Click += (_, _) => LoadPublishers();
        searchBox.Controls.Add(searchButton);

        _search.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadPublishers();
            }
        };

        layout.Controls.Add(fields, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(searchBox, 0, 2);
        layout.Controls.Add(_grid, 0, 3);

        Controls.Add(layout);

        _grid.CellClick += SelectRow;

        Load += (_, _) => LoadPublishers();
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

    private void LoadPublishers()
    {
        try
        {
            _grid.DataSource = _service.GetAll(_search.Text);

            SetHeader("PublisherID", "Mã NXB");
            SetHeader("PublisherName", "Tên nhà xuất bản");
            SetHeader("Address", "Địa chỉ");
            SetHeader("Phone", "Số điện thoại");
            SetHeader("IsActive", "Đang hoạt động");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không tải được danh sách nhà xuất bản.\n\n" + ex.Message,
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
            var publisher = new Publisher
            {
                PublisherID = _selectedId,
                PublisherName = _name.Text,
                Address = _address.Text,
                Phone = _phone.Text
            };

            if (isUpdate)
                _service.Update(publisher);
            else
                _service.Add(publisher);

            MessageBox.Show(
                isUpdate
                    ? "Cập nhật nhà xuất bản thành công!"
                    : "Thêm nhà xuất bản thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            LoadPublishers();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể lưu nhà xuất bản",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void SelectRow(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        DataGridViewRow row = _grid.Rows[e.RowIndex];

        _selectedId = Convert.ToInt32(row.Cells["PublisherID"].Value);

        _name.Text = Convert.ToString(
            row.Cells["PublisherName"].Value) ?? "";

        _address.Text = row.Cells["Address"].Value == DBNull.Value
            ? ""
            : Convert.ToString(row.Cells["Address"].Value) ?? "";

        _phone.Text = row.Cells["Phone"].Value == DBNull.Value
            ? ""
            : Convert.ToString(row.Cells["Phone"].Value) ?? "";

        _selectedIsActive = Convert.ToBoolean(
            row.Cells["IsActive"].Value);

        _toggleButton.Text = _selectedIsActive
            ? "Ngừng hoạt động"
            : "Kích hoạt lại";
    }

    private void DeletePublisher(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Hãy chọn nhà xuất bản cần xóa.");
            return;
        }

        if (MessageBox.Show(
            "Bạn có chắc chắn muốn xóa vĩnh viễn nhà xuất bản này?\n\n" +
            "Nếu nhà xuất bản đang được sử dụng trong sách, hệ thống sẽ từ chối xóa.",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _service.Delete(_selectedId);

            MessageBox.Show(
                "Xóa nhà xuất bản thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            LoadPublishers();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể xóa nhà xuất bản",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void ToggleActive(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Hãy chọn nhà xuất bản cần cập nhật.");
            return;
        }

        string action = _selectedIsActive
            ? "ngừng hoạt động"
            : "kích hoạt lại";

        if (MessageBox.Show(
            $"Bạn muốn {action} nhà xuất bản này?",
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
            LoadPublishers();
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
        _address.Clear();
        _phone.Clear();

        _toggleButton.Text = "Ngừng hoạt động";
        _grid.ClearSelection();
    }
}