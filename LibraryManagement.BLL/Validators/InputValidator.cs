
using System;
using System.Text.RegularExpressions;

namespace LibraryManagement.BLL.Validators
{
    public static class InputValidator
    {
        // Kiểm tra chuỗi bắt buộc
        public static bool IsRequired(string? value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        // Kiểm tra độ dài chuỗi
        public static bool IsValidLength(string? value, int maxLength)
        {
            return value == null || value.Length <= maxLength;
        }

        // Kiểm tra số điện thoại
        public static bool IsValidPhone(string? phone)
        {
            return string.IsNullOrWhiteSpace(phone) ||
                   Regex.IsMatch(phone.Trim(), @"^[0-9]{9,20}$");
        }

        // Kiểm tra email
        public static bool IsValidEmail(string? email)
        {
            return string.IsNullOrWhiteSpace(email) ||
                   Regex.IsMatch(email.Trim(),
                       @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Kiểm tra ngày sinh
        public static bool IsValidBirthDate(DateTime? date)
        {
            return !date.HasValue || date.Value.Date <= DateTime.Today;
        }

        // Kiểm tra giới tính
        public static bool IsValidGender(string? gender)
        {
            return string.IsNullOrWhiteSpace(gender) ||
                   gender == "Nam" ||
                   gender == "Nữ" ||
                   gender == "Khác";
        }
    }
}
