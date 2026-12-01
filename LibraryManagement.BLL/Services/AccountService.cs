using System;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Models;

namespace LibraryManagement.BLL.Services
{
    public class AccountService
    {
        private readonly AccountRepository _accountRepository;

        public AccountService()
        {
            _accountRepository = new AccountRepository();
        }

        public Account? GetAccountByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException(
                    "Tên đăng nhập không được để trống.");
            }

            username = username.Trim();

            if (username.Length > 50)
            {
                throw new ArgumentException(
                    "Tên đăng nhập không được vượt quá 50 ký tự.");
            }

            return _accountRepository.GetByUsername(username);
        }

        public Account? GetAccountById(int accountID)
        {
            if (accountID <= 0)
            {
                throw new ArgumentException(
                    "Mã tài khoản không hợp lệ.");
            }

            return _accountRepository.GetById(accountID);
        }

        public bool IsAccountActive(int accountID)
        {
            Account? account = GetAccountById(accountID);

            return account != null && account.IsActive;
        }

        // Đăng nhập và kiểm tra mật khẩu
        public Account? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            username = username.Trim();

            if (username.Length > 50)
            {
                return null;
            }

            Account? account =
                _accountRepository.GetByUsername(username);

            if (account == null || !account.IsActive)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(account.PasswordHash) ||
                account.PasswordHash == "PLACEHOLDER-ONLY")
            {
                return null;
            }

            try
            {
                bool isValid = BCrypt.Net.BCrypt.Verify(
                    password, account.PasswordHash);

                if (!isValid)
                {
                    return null;
                }

                account.PasswordHash = string.Empty;

                return account;
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return null;
            }
        }

        // Mã hóa mật khẩu bằng BCrypt
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "Mật khẩu không được để trống.");
            }

            if (password.Length < 8)
            {
                throw new ArgumentException(
                    "Mật khẩu phải có ít nhất 8 ký tự.");
            }

            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Thiết lập mật khẩu cho tài khoản
        public bool SetAccountPassword(int accountID, string password)
        {
            if (accountID <= 0)
            {
                throw new ArgumentException(
                    "Mã tài khoản không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 8)
            {
                throw new ArgumentException(
                    "Mật khẩu phải có ít nhất 8 ký tự.");
            }

            Account? account = _accountRepository.GetById(accountID);

            if (account == null)
            {
                throw new ArgumentException(
                    "Tài khoản không tồn tại.");
            }

            string passwordHash = HashPassword(password);

            return _accountRepository.UpdatePasswordHash(
                accountID, passwordHash);
        }
    }
}