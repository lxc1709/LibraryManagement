using System;
using System.Collections.Generic;

namespace LibraryManagement.Models;

// Trạng thái phiếu mượn - khớp CHECK constraint CK_PhieuMuon_TrangThai
public static class BorrowStatus
{
    public const string Borrowing = "Đang mượn";
    public const string Returned = "Đã trả";
    public const string Overdue = "Quá hạn";
    public const string Cancelled = "Đã hủy";
}

// Bảng PhieuMuon
public class Borrow
{
    public int BorrowID { get; set; }               // MaPhieuMuon
    public int ReaderID { get; set; }               // MaDocGia
    public int AccountID { get; set; }              // MaTaiKhoan (nhân viên lập phiếu)
    public DateTime BorrowDate { get; set; }        // NgayMuon
    public DateTime DueDate { get; set; }           // HanTra
    public string Status { get; set; } = "";        // TrangThai

    // Chỉ để hiển thị (JOIN DocGia)
    public string ReaderName { get; set; } = string.Empty;

    // Các dòng chi tiết của phiếu
    public List<BorrowDetail> Details { get; set; } = new List<BorrowDetail>();

    // Bảng không có cột mã riêng -> sinh từ ID để hiển thị (PM0001)
    public string BorrowCode => "PM" + BorrowID.ToString("D4");
}
