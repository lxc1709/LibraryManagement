
using System;
using System.Collections.Generic;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Models;

namespace LibraryManagement.BLL.Services
{
    public class BookService
    {
        private readonly BookRepository _bookRepository;

        public BookService()
        {
            _bookRepository = new BookRepository();
        }

        // 1. Lấy danh sách sách
        public List<Book> GetAllBooks()
        {
            return _bookRepository.GetAll();
        }

        // 2. Tìm kiếm sách
        public List<Book> SearchBooks(string keyword)
        {
            return _bookRepository.Search(keyword?.Trim() ?? "");
        }

        // 3. Thêm sách
        public int AddBook(Book book)
        {
            ValidateBook(book);

            if (book.BookID != 0)
                throw new ArgumentException("Không được tự nhập mã sách.");

            book.BookName = book.BookName.Trim();

            return _bookRepository.Add(book);
        }

        // 4. Cập nhật sách
        public bool UpdateBook(Book book)
        {
            ValidateBook(book);

            if (book.BookID <= 0)
                throw new ArgumentException("Mã sách không hợp lệ.");

            book.BookName = book.BookName.Trim();

            return _bookRepository.Update(book);
        }

        // 5. Ngừng hoạt động sách
        public bool DeactivateBook(int bookID)
        {
            if (bookID <= 0)
                throw new ArgumentException("Mã sách không hợp lệ.");

            return _bookRepository.Deactivate(bookID);
        }

        // 6. Kiểm tra dữ liệu sách
        private void ValidateBook(Book book)
        {
            ArgumentNullException.ThrowIfNull(book);

            if (string.IsNullOrWhiteSpace(book.BookName))
                throw new ArgumentException("Tên sách không được để trống.");

            if (book.BookName.Trim().Length > 200)
                throw new ArgumentException("Tên sách không được vượt quá 200 ký tự.");

            if (book.AuthorID <= 0)
                throw new ArgumentException("Vui lòng chọn tác giả hợp lệ.");

            if (book.CategoryID <= 0)
                throw new ArgumentException("Vui lòng chọn thể loại hợp lệ.");

            if (book.PublisherID <= 0)
                throw new ArgumentException("Vui lòng chọn nhà xuất bản hợp lệ.");

            if (book.PublishYear.HasValue &&
                (book.PublishYear.Value < 1 ||
                 book.PublishYear.Value > DateTime.Today.Year))
                throw new ArgumentException("Năm xuất bản không hợp lệ.");

            if (book.Price < 0)
                throw new ArgumentException("Giá sách không được âm.");

            if (book.TotalQuantity < 0)
                throw new ArgumentException("Tổng số lượng không được âm.");
        }
        public List<Author> GetAuthors()
        {
            return _bookRepository.GetAuthors();
        }

        public List<Category> GetCategories()
        {
            return _bookRepository.GetCategories();
        }

        public List<Publisher> GetPublishers()
        {
            return _bookRepository.GetPublishers();
        }
    }
}

