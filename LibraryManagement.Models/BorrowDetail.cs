namespace LibraryManagement.Models;

// Bảng ChiTietPhieuMuon
public class BorrowDetail
{
    public int BorrowDetailID { get; set; }         // MaChiTietPhieuMuon
    public int BorrowID { get; set; }               // MaPhieuMuon
    public int BookID { get; set; }                 // MaSach
    public int Quantity { get; set; }               // SoLuong
    public int ReturnedQuantity { get; set; }       // SoLuongDaTra
    public string Status { get; set; } = "";        // TrangThai

    // Chỉ để hiển thị (JOIN Sach)
    public string BookTitle { get; set; } = string.Empty;

    public int RemainingQuantity => Quantity - ReturnedQuantity;
}
