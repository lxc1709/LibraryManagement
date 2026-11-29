USE LibraryManagementDB;
GO
INSERT INTO Account (Username, PasswordHash, Role) VALUES ('admin','PLACEHOLDER-ONLY',N'Admin'),('staff','PLACEHOLDER-ONLY',N'Staff');
INSERT INTO Author (AuthorName) VALUES (N'Nguyễn Nhật Ánh'),(N'Tô Hoài'),(N'Nam Cao');
INSERT INTO Category (CategoryName) VALUES (N'Truyện'),(N'Văn học'),(N'Khoa học');
INSERT INTO Publisher (PublisherName, Address, Phone) VALUES (N'Nhà xuất bản Kim Đồng',N'Hà Nội','0241234567'),(N'Nhà xuất bản Giáo dục',N'Hà Nội','0241234568');
INSERT INTO Reader (FullName,DateOfBirth,Gender,Phone,Address,Email) VALUES (N'Nguyễn Văn A','2005-01-01',N'Nam','0911111111',N'Hà Nội','a@example.com'),(N'Trần Thị B','2005-02-02',N'Nữ','0922222222',N'Hà Nội','b@example.com');
INSERT INTO Book (BookName,AuthorID,CategoryID,PublisherID,PublishYear,Price,TotalQuantity,AvailableQuantity) VALUES (N'Mắt biếc',1,1,1,2018,75000,10,10),(N'Dế Mèn phiêu lưu ký',2,1,1,2020,50000,8,8),(N'Lão Hạc',3,2,2,2019,40000,5,5);
GO
