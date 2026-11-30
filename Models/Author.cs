
namespace LibraryManagement.Models;

public class Author
{
    // Ma tac gia
    public int MaTacGia { get; set; }

    // Ten tac gia
    public string TenTacGia { get; set; } = string.Empty;

    // Mo ta tac gia
    public string? MoTa { get; set; }

    // Trang thai hoat dong
    public bool DangHoatDong { get; set; } = true;
}
