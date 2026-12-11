using System;
using System.Collections.Generic;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Models;
using LibraryManagement.BLL.Validators;

namespace LibraryManagement.BLL.Services
{
    public class ReaderService
    {
        private readonly ReaderRepository _readerRepository;

        public ReaderService()
        {
            _readerRepository = new ReaderRepository();
        }

        // 1. Lấy danh sách độc giả
        public List<Reader> GetAllReaders()
        {
            return _readerRepository.GetAll();
        }

        // 2. Tìm kiếm độc giả
        public List<Reader> SearchReaders(string keyword)
        {
            return _readerRepository.Search(keyword?.Trim() ?? "");
        }

        // 3. Thêm độc giả
        public int AddReader(Reader reader)
        {
            ValidateReader(reader);

            if (reader.ReaderID != 0)
                throw new ArgumentException("Không được tự nhập mã độc giả.");

            reader.FullName = reader.FullName.Trim();
            reader.RegisterDate = DateTime.Today;
            reader.IsActive = true;

            return _readerRepository.Add(reader);
        }

        // 4. Cập nhật độc giả
        public bool UpdateReader(Reader reader)
        {
            ValidateReader(reader);

            if (reader.ReaderID <= 0)
                throw new ArgumentException("Mã độc giả không hợp lệ.");

            reader.FullName = reader.FullName.Trim();

            return _readerRepository.Update(reader);
        }

        // 5. Ngừng hoạt động độc giả
        public bool DeactivateReader(int readerID)
        {
            if (readerID <= 0)
                throw new ArgumentException("Mã độc giả không hợp lệ.");

            return _readerRepository.Deactivate(readerID);
        }

        // 6. Kích hoạt lại độc giả
        public bool ActivateReader(int readerID)
        {
            if (readerID <= 0)
                throw new ArgumentException("Mã độc giả không hợp lệ.");

            return _readerRepository.Activate(readerID);
        }

        // 7. Xóa vĩnh viễn độc giả
        public bool DeleteReader(int readerID)
        {
            if (readerID <= 0)
                throw new ArgumentException("Mã độc giả không hợp lệ.");

            return _readerRepository.Delete(readerID);
        }

        // 8. Kiểm tra dữ liệu độc giả
        private void ValidateReader(Reader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);

            if (!InputValidator.IsRequired(reader.FullName))
                throw new ArgumentException("Họ tên độc giả không được để trống.");

            if (!InputValidator.IsValidLength(reader.FullName, 100))
                throw new ArgumentException("Họ tên không được vượt quá 100 ký tự.");

            if (!InputValidator.IsValidGender(reader.Gender))
                throw new ArgumentException("Giới tính không hợp lệ.");

            if (!InputValidator.IsValidBirthDate(reader.DateOfBirth))
                throw new ArgumentException("Ngày sinh không được lớn hơn ngày hiện tại.");

            if (!InputValidator.IsValidPhone(reader.Phone))
                throw new ArgumentException("Số điện thoại phải có từ 9 đến 20 chữ số.");

            if (!InputValidator.IsValidEmail(reader.Email))
                throw new ArgumentException("Email không đúng định dạng.");

            if (!InputValidator.IsValidLength(reader.Phone, 20))
                throw new ArgumentException("Số điện thoại không được vượt quá 20 ký tự.");

            if (!InputValidator.IsValidLength(reader.Address, 250))
                throw new ArgumentException("Địa chỉ không được vượt quá 250 ký tự.");

            if (!InputValidator.IsValidLength(reader.Email, 100))
                throw new ArgumentException("Email không được vượt quá 100 ký tự.");
        }
    }
}