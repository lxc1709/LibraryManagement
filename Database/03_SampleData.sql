
USE LibraryManagementDB;
GO

-- =============================================
-- 1. THEM TAI KHOAN
-- =============================================

INSERT INTO TaiKhoan
    (TenDangNhap, MatKhauHash, VaiTro)
VALUES
    ('admin', 'PLACEHOLDER-ONLY', N'Admin'),
    ('staff', 'PLACEHOLDER-ONLY', N'Librarian');
GO

-- =============================================
-- 2. THEM TAC GIA
-- =============================================

INSERT INTO TacGia (TenTacGia)
VALUES
    (N'Nguyễn Nhật Ánh'),
    (N'Tô Hoài'),
    (N'Nam Cao');
GO

-- =============================================
-- 3. THEM THE LOAI
-- =============================================

INSERT INTO TheLoai (TenTheLoai)
VALUES
    (N'Truyện'),
    (N'Văn học'),
    (N'Khoa học');
GO

-- =============================================
-- 4. THEM NHA XUAT BAN
-- =============================================

INSERT INTO NhaXuatBan
    (TenNhaXuatBan, DiaChi, SoDienThoai)
VALUES
    (N'Nhà xuất bản Kim Đồng', N'Hà Nội', '0241234567'),
    (N'Nhà xuất bản Giáo dục', N'Hà Nội', '0241234568');
GO

-- =============================================
-- 5. THEM DOC GIA
-- =============================================

INSERT INTO DocGia
    (HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, Email)
VALUES
    (N'Nguyễn Văn A', '2005-01-01', N'Nam',
     '0911111111', N'Hà Nội', 'a@example.com'),

    (N'Trần Thị B', '2005-02-02', N'Nữ',
     '0922222222', N'Hà Nội', 'b@example.com');
GO

-- =============================================
-- 6. THEM TAI KHOAN DOC GIA
-- =============================================

INSERT INTO TaiKhoan
    (TenDangNhap, MatKhauHash, VaiTro, MaDocGia)
VALUES
    ('reader_a', 'PLACEHOLDER-ONLY', N'Reader', 1),
    ('reader_b', 'PLACEHOLDER-ONLY', N'Reader', 2);
GO

-- =============================================
-- 7. THEM SACH
-- =============================================

INSERT INTO Sach
    (TenSach, MaTacGia, MaTheLoai, MaNhaXuatBan,
     NamXuatBan, GiaTien, TongSoLuong, SoLuongCon)
VALUES
    (N'Mắt biếc', 1, 1, 1, 2018, 75000, 10, 10),
    (N'Dế Mèn phiêu lưu ký', 2, 1, 1, 2020, 50000, 8, 8),
    (N'Lão Hạc', 3, 2, 2, 2019, 40000, 5, 5);
GO

-- =============================================
-- 8. KIEM TRA DU LIEU
-- =============================================

SELECT * FROM TaiKhoan;
SELECT * FROM TacGia;
SELECT * FROM TheLoai;
SELECT * FROM NhaXuatBan;
SELECT * FROM DocGia;
SELECT * FROM Sach;
GO
