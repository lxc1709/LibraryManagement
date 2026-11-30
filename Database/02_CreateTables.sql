
-- =============================================
-- 1. TAO DATABASE
-- =============================================

USE master;
GO

IF DB_ID('LibraryManagementDB') IS NULL
BEGIN
    CREATE DATABASE LibraryManagementDB;
END
GO

USE LibraryManagementDB;
GO

-- =============================================
-- 2. BANG ACCOUNT
-- =============================================

CREATE TABLE Account
(
    AccountID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    ReaderID INT NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_Account_Role
    CHECK
    (
        (Role IN (N'Admin', N'Librarian')
            AND ReaderID IS NULL)
        OR
        (Role = N'Reader'
            AND ReaderID IS NOT NULL)
    )
);
GO

-- =============================================
-- 3. BANG AUTHOR
-- =============================================

CREATE TABLE Author
(
    AuthorID INT IDENTITY(1,1) PRIMARY KEY,
    AuthorName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- 4. BANG CATEGORY
-- =============================================

CREATE TABLE Category
(
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- 5. BANG PUBLISHER
-- =============================================

CREATE TABLE Publisher
(
    PublisherID INT IDENTITY(1,1) PRIMARY KEY,
    PublisherName NVARCHAR(150) NOT NULL,
    Address NVARCHAR(250),
    Phone VARCHAR(20),
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- 6. BANG READER
-- =============================================

CREATE TABLE Reader
(
    ReaderID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    DateOfBirth DATE,
    Gender NVARCHAR(10),
    Phone VARCHAR(20),
    Address NVARCHAR(250),
    Email VARCHAR(100),
    RegisterDate DATE NOT NULL
        DEFAULT CONVERT(DATE, GETDATE()),
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_Reader_Gender
    CHECK
    (
        Gender IS NULL
        OR Gender IN (N'Nam', N'Nữ', N'Khác')
    ),

    CONSTRAINT CK_Reader_DateOfBirth
    CHECK
    (
        DateOfBirth IS NULL
        OR DateOfBirth <= CONVERT(DATE, GETDATE())
    )
);
GO

-- =============================================
-- 7. THEM KHOA NGOAI ACCOUNT - READER
-- =============================================

ALTER TABLE Account
ADD CONSTRAINT FK_Account_Reader
FOREIGN KEY (ReaderID)
REFERENCES Reader(ReaderID);
GO

CREATE UNIQUE INDEX UQ_Account_ReaderID
ON Account(ReaderID)
WHERE ReaderID IS NOT NULL;
GO

-- =============================================
-- 8. BANG BOOK
-- =============================================

CREATE TABLE Book
(
    BookID INT IDENTITY(1,1) PRIMARY KEY,
    BookName NVARCHAR(200) NOT NULL,
    AuthorID INT NOT NULL,
    CategoryID INT NOT NULL,
    PublisherID INT NOT NULL,
    PublishYear INT,
    Price DECIMAL(12,2) NOT NULL DEFAULT 0,
    TotalQuantity INT NOT NULL DEFAULT 0,
    AvailableQuantity INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Book_Author
    FOREIGN KEY (AuthorID)
    REFERENCES Author(AuthorID),

    CONSTRAINT FK_Book_Category
    FOREIGN KEY (CategoryID)
    REFERENCES Category(CategoryID),

    CONSTRAINT FK_Book_Publisher
    FOREIGN KEY (PublisherID)
    REFERENCES Publisher(PublisherID),

    CONSTRAINT CK_Book_Price
    CHECK (Price >= 0),

    CONSTRAINT CK_Book_Total
    CHECK (TotalQuantity >= 0),

    CONSTRAINT CK_Book_Available
    CHECK
    (
        AvailableQuantity >= 0
        AND AvailableQuantity <= TotalQuantity
    ),

    CONSTRAINT CK_Book_PublishYear
    CHECK
    (
        PublishYear IS NULL
        OR PublishYear BETWEEN 1 AND YEAR(GETDATE())
    )
);
GO

-- =============================================
-- 9. BANG BORROW
-- =============================================

CREATE TABLE Borrow
(
    BorrowID INT IDENTITY(1,1) PRIMARY KEY,
    ReaderID INT NOT NULL,
    AccountID INT NOT NULL,
    BorrowDate DATE NOT NULL
        DEFAULT CONVERT(DATE, GETDATE()),
    DueDate DATE NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT N'Đang mượn',

    CONSTRAINT FK_Borrow_Reader
    FOREIGN KEY (ReaderID)
    REFERENCES Reader(ReaderID),

    CONSTRAINT FK_Borrow_Account
    FOREIGN KEY (AccountID)
    REFERENCES Account(AccountID),

    CONSTRAINT CK_Borrow_DueDate
    CHECK (DueDate >= BorrowDate),

    CONSTRAINT CK_Borrow_Status
    CHECK
    (
        Status IN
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
-- 10. BANG BORROWDETAIL
-- =============================================

CREATE TABLE BorrowDetail
(
    BorrowDetailID INT IDENTITY(1,1) PRIMARY KEY,
    BorrowID INT NOT NULL,
    BookID INT NOT NULL,
    Quantity INT NOT NULL,
    ReturnedQuantity INT NOT NULL DEFAULT 0,
    Status NVARCHAR(30) NOT NULL DEFAULT N'Đang mượn',

    CONSTRAINT FK_BorrowDetail_Borrow
    FOREIGN KEY (BorrowID)
    REFERENCES Borrow(BorrowID),

    CONSTRAINT FK_BorrowDetail_Book
    FOREIGN KEY (BookID)
    REFERENCES Book(BookID),

    CONSTRAINT CK_BorrowDetail_Quantity
    CHECK (Quantity > 0),

    CONSTRAINT CK_BorrowDetail_Returned
    CHECK
    (
        ReturnedQuantity >= 0
        AND ReturnedQuantity <= Quantity
    ),

    CONSTRAINT CK_BorrowDetail_Status
    CHECK
    (
        Status IN
        (
            N'Đang mượn',
            N'Đã trả',
            N'Đã hủy'
        )
    ),

    CONSTRAINT UQ_BorrowDetail_Borrow_Book
    UNIQUE (BorrowID, BookID)
);
GO

-- =============================================
-- 11. CAC INDEX HO TRO TRUY VAN
-- =============================================

CREATE INDEX IX_Book_AuthorID
ON Book(AuthorID);

CREATE INDEX IX_Book_CategoryID
ON Book(CategoryID);

CREATE INDEX IX_Book_PublisherID
ON Book(PublisherID);

CREATE INDEX IX_Borrow_ReaderID
ON Borrow(ReaderID);

CREATE INDEX IX_Borrow_AccountID
ON Borrow(AccountID);

CREATE INDEX IX_BorrowDetail_BookID
ON BorrowDetail(BookID);
GO

-- =============================================
-- 12. KIEM TRA CAC BANG DA TAO
-- =============================================

SELECT
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

PRINT N'Tao database LibraryManagementDB thanh cong!';
GO
