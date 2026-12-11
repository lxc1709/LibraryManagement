
-- =============================================
-- 1. TAO DATABASE
-- =============================================

USE master;
GO

IF DB_ID('LibraryManagementDB') IS NULL
    CREATE DATABASE LibraryManagementDB;
GO

USE LibraryManagementDB;
GO

-- =============================================
-- 2. BANG TAI KHOAN
-- =============================================

CREATE TABLE TaiKhoan
(
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhauHash VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL,
    MaDocGia INT NULL,
    DangHoatDong BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_TaiKhoan_VaiTro
    CHECK
    (
        (VaiTro IN (N'Admin', N'Librarian')
            AND MaDocGia IS NULL)
        OR
        (VaiTro = N'Reader'
            AND MaDocGia IS NOT NULL)
    )
);
GO

-- =============================================
-- 3. BANG TAC GIA
-- =============================================

CREATE TABLE TacGia
(
    MaTacGia INT IDENTITY(1,1) PRIMARY KEY,
    TenTacGia NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500),
    DangHoatDong BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- 4. BANG THE LOAI
-- =============================================

CREATE TABLE TheLoai
(
    MaTheLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenTheLoai NVARCHAR(100) NOT NULL UNIQUE,
    MoTa NVARCHAR(500),
    DangHoatDong BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- 5. BANG NHA XUAT BAN
-- =============================================

CREATE TABLE NhaXuatBan
(
    MaNhaXuatBan INT IDENTITY(1,1) PRIMARY KEY,
    TenNhaXuatBan NVARCHAR(150) NOT NULL,
    DiaChi NVARCHAR(250),
    SoDienThoai VARCHAR(20),
    DangHoatDong BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- 6. BANG DOC GIA
-- =============================================

CREATE TABLE DocGia
(
    MaDocGia INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    SoDienThoai VARCHAR(20),
    DiaChi NVARCHAR(250),
    Email VARCHAR(100),
    NgayDangKy DATE NOT NULL
        DEFAULT CONVERT(DATE, GETDATE()),
    DangHoatDong BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_DocGia_GioiTinh
    CHECK
    (
        GioiTinh IS NULL
        OR GioiTinh IN (N'Nam', N'Nữ', N'Khác')
    ),

    CONSTRAINT CK_DocGia_NgaySinh
    CHECK
    (
        NgaySinh IS NULL
        OR NgaySinh <= CONVERT(DATE, GETDATE())
    )
);
GO

-- =============================================
-- 7. KHOA NGOAI TAI KHOAN - DOC GIA
-- =============================================

ALTER TABLE TaiKhoan
ADD CONSTRAINT FK_TaiKhoan_DocGia
FOREIGN KEY (MaDocGia)
REFERENCES DocGia(MaDocGia);
GO

CREATE UNIQUE INDEX UQ_TaiKhoan_MaDocGia
ON TaiKhoan(MaDocGia)
WHERE MaDocGia IS NOT NULL;
GO

-- =============================================
-- 8. BANG SACH
-- =============================================

CREATE TABLE Sach
(
    MaSach INT IDENTITY(1,1) PRIMARY KEY,
    TenSach NVARCHAR(200) NOT NULL,
    MaTacGia INT NOT NULL,
    MaTheLoai INT NOT NULL,
    MaNhaXuatBan INT NOT NULL,
    NamXuatBan INT,
    GiaTien DECIMAL(12,2) NOT NULL DEFAULT 0,
    TongSoLuong INT NOT NULL DEFAULT 0,
    SoLuongCon INT NOT NULL DEFAULT 0,
    DangHoatDong BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Sach_TacGia
    FOREIGN KEY (MaTacGia)
    REFERENCES TacGia(MaTacGia),

    CONSTRAINT FK_Sach_TheLoai
    FOREIGN KEY (MaTheLoai)
    REFERENCES TheLoai(MaTheLoai),

    CONSTRAINT FK_Sach_NhaXuatBan
    FOREIGN KEY (MaNhaXuatBan)
    REFERENCES NhaXuatBan(MaNhaXuatBan),

    CONSTRAINT CK_Sach_GiaTien
    CHECK (GiaTien >= 0),

    CONSTRAINT CK_Sach_TongSoLuong
    CHECK (TongSoLuong >= 0),

    CONSTRAINT CK_Sach_SoLuongCon
    CHECK
    (
        SoLuongCon >= 0
        AND SoLuongCon <= TongSoLuong
    ),

    CONSTRAINT CK_Sach_NamXuatBan
    CHECK
    (
        NamXuatBan IS NULL
        OR NamXuatBan BETWEEN 1 AND YEAR(GETDATE())
    )
);
GO

-- =============================================
-- 9. BANG PHIEU MUON
-- =============================================

CREATE TABLE PhieuMuon
(
    MaPhieuMuon INT IDENTITY(1,1) PRIMARY KEY,
    MaDocGia INT NOT NULL,
    MaTaiKhoan INT NOT NULL,
    NgayMuon DATE NOT NULL
        DEFAULT CONVERT(DATE, GETDATE()),
    HanTra DATE NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL
        DEFAULT N'Đang mượn',

    CONSTRAINT FK_PhieuMuon_DocGia
    FOREIGN KEY (MaDocGia)
    REFERENCES DocGia(MaDocGia),

    CONSTRAINT FK_PhieuMuon_TaiKhoan
    FOREIGN KEY (MaTaiKhoan)
    REFERENCES TaiKhoan(MaTaiKhoan),

    CONSTRAINT CK_PhieuMuon_HanTra
    CHECK (HanTra >= NgayMuon),

    CONSTRAINT CK_PhieuMuon_TrangThai
    CHECK
    (
        TrangThai IN
        (
            N'Đang mượn',
            N'Đã trả',
            N'Quá hạn',
            N'Đã hủy'
        )
    )
);
GO

-- =============================================
-- 10. BANG CHI TIET PHIEU MUON
-- =============================================

CREATE TABLE ChiTietPhieuMuon
(
    MaChiTietPhieuMuon INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieuMuon INT NOT NULL,
    MaSach INT NOT NULL,
    SoLuong INT NOT NULL,
    SoLuongDaTra INT NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(30) NOT NULL
        DEFAULT N'Đang mượn',

    CONSTRAINT FK_ChiTietPhieuMuon_PhieuMuon
    FOREIGN KEY (MaPhieuMuon)
    REFERENCES PhieuMuon(MaPhieuMuon),

    CONSTRAINT FK_ChiTietPhieuMuon_Sach
    FOREIGN KEY (MaSach)
    REFERENCES Sach(MaSach),

    CONSTRAINT CK_ChiTietPhieuMuon_SoLuong
    CHECK (SoLuong > 0),

    CONSTRAINT CK_ChiTietPhieuMuon_SoLuongDaTra
    CHECK
    (
        SoLuongDaTra >= 0
        AND SoLuongDaTra <= SoLuong
    ),

    CONSTRAINT CK_ChiTietPhieuMuon_TrangThai
    CHECK
    (
        TrangThai IN
        (
            N'Đang mượn',
            N'Đã trả',
            N'Đã hủy'
        )
    ),

    CONSTRAINT UQ_ChiTietPhieuMuon_PhieuMuon_Sach
    UNIQUE (MaPhieuMuon, MaSach)
);
GO

-- =============================================
-- 11. CAC INDEX
-- =============================================

CREATE INDEX IX_Sach_MaTacGia
ON Sach(MaTacGia);

CREATE INDEX IX_Sach_MaTheLoai
ON Sach(MaTheLoai);

CREATE INDEX IX_Sach_MaNhaXuatBan
ON Sach(MaNhaXuatBan);

CREATE INDEX IX_PhieuMuon_MaDocGia
ON PhieuMuon(MaDocGia);

CREATE INDEX IX_PhieuMuon_MaTaiKhoan
ON PhieuMuon(MaTaiKhoan);

CREATE INDEX IX_ChiTietPhieuMuon_MaSach
ON ChiTietPhieuMuon(MaSach);
GO

-- =============================================
-- 12. KIEM TRA DATABASE
-- =============================================

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

PRINT N'Tao database thanh cong!';
GO


-- =============================================
-- 13. BANG LICH SU TRA SACH
-- =============================================

CREATE TABLE LichSuTraSach
(
    MaLichSu INT IDENTITY(1,1) PRIMARY KEY,

    MaChiTietPhieuMuon INT NOT NULL,

    SoLuongTra INT NOT NULL,

    NgayTra DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    SoNgayQuaHan INT NOT NULL,

    CONSTRAINT FK_LichSuTraSach_ChiTietPhieuMuon
    FOREIGN KEY (MaChiTietPhieuMuon)
    REFERENCES ChiTietPhieuMuon(MaChiTietPhieuMuon),

    CONSTRAINT CK_LichSuTraSach_SoLuongTra
    CHECK (SoLuongTra > 0),

    CONSTRAINT CK_LichSuTraSach_SoNgayQuaHan
    CHECK (SoNgayQuaHan >= 0)
);
GO

-- =============================================
-- CAP NHAT BANG LICH SU TRA SACH
-- =============================================

IF OBJECT_ID(N'dbo.LichSuTraSach', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LichSuTraSach
    (
        MaLichSu INT IDENTITY(1,1) PRIMARY KEY,

        MaChiTietPhieuMuon INT NOT NULL,

        SoLuongTra INT NOT NULL,

        NgayTra DATETIME2 NOT NULL
            DEFAULT SYSDATETIME(),

        SoNgayQuaHan INT NOT NULL,

        CONSTRAINT FK_LichSuTraSach_ChiTietPhieuMuon
        FOREIGN KEY (MaChiTietPhieuMuon)
        REFERENCES dbo.ChiTietPhieuMuon(MaChiTietPhieuMuon),

        CONSTRAINT CK_LichSuTraSach_SoLuongTra
        CHECK (SoLuongTra > 0),

        CONSTRAINT CK_LichSuTraSach_SoNgayQuaHan
        CHECK (SoNgayQuaHan >= 0)
    );

    PRINT N'Tạo bảng LichSuTraSach thành công!';
END
ELSE
BEGIN
    PRINT N'Bảng LichSuTraSach đã tồn tại!';
END;
GO

-- Kiểm tra cấu trúc bảng
SELECT *
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'LichSuTraSach'
ORDER BY ORDINAL_POSITION;
GO
