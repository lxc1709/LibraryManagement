using System;

namespace LibraryManagement.Models;

// Bảng DocGia
public class Reader
{
    public int ReaderID { get; set; }                       // MaDocGia
    public string FullName { get; set; } = string.Empty;    // HoTen (bắt buộc)
    public DateTime? DateOfBirth { get; set; }              // NgaySinh
    public string? Gender { get; set; }                     // GioiTinh: Nam / Nữ / Khác
    public string? Phone { get; set; }                      // SoDienThoai
    public string? Address { get; set; }                    // DiaChi
    public string? Email { get; set; }                      // Email
    public DateTime RegisterDate { get; set; }              // NgayDangKy
    public bool IsActive { get; set; } = true;              // DangHoatDong

    // Bảng DocGia không có cột mã riêng -> sinh từ ID để hiển thị (DG0001)
    public string ReaderCode => "DG" + ReaderID.ToString("D4");
}
