using System.Data;
using LibraryManagement.DAL;
using LibraryManagement.Models;

namespace LibraryManagement.BLL;

public class BookService
{
    private const decimal MaximumPrice = 9_999_999_999.99m;

    private readonly BookDAL _bookDAL = new();
    private readonly LookupDAL _lookupDAL = new();

    public DataTable GetAll(string keyword = "")
        => _bookDAL.GetAll(keyword.Trim());

    public DataTable GetAuthors(int includeId = 0)
        => _lookupDAL.GetAuthors(includeId);

    public DataTable GetCategories(int includeId = 0)
        => _lookupDAL.GetCategories(includeId);

    public DataTable GetPublishers(int includeId = 0)
        => _lookupDAL.GetPublishers(includeId);

    public void Add(Book book)
    {
        Validate(book);
        _bookDAL.Add(book);
    }

    public void Update(Book book)
    {
        if (book.BookID <= 0)
            throw new ArgumentException("Hãy chọn sách cần sửa.");

        Validate(book);
        _bookDAL.Update(book);
    }

    public void SetActive(int bookId, bool isActive)
    {
        if (bookId <= 0)
            throw new ArgumentException("Hãy chọn sách.");

        _bookDAL.SetActive(bookId, isActive);
    }

    // Xóa vĩnh viễn sách khỏi cơ sở dữ liệu.
    public void Delete(int bookId)
    {
        if (bookId <= 0)
            throw new ArgumentException("Hãy chọn sách cần xóa.");

        _bookDAL.Delete(bookId);
    }

    private static void Validate(Book book)
    {
        book.BookName = book.BookName?.Trim() ?? "";

        if (book.BookName.Length == 0)
            throw new ArgumentException(
                "Tên sách không được để trống.");

        if (book.BookName.Length > 200)
            throw new ArgumentException(
                "Tên sách không được vượt quá 200 ký tự.");

        if (book.AuthorID <= 0 ||
            book.CategoryID <= 0 ||
            book.PublisherID <= 0)
        {
            throw new ArgumentException(
                "Hãy chọn tác giả, thể loại và nhà xuất bản.");
        }

        if (book.PublishYear is < 1 ||
            book.PublishYear > DateTime.Today.Year)
        {
            throw new ArgumentException(
                $"Năm xuất bản phải từ 1 đến {DateTime.Today.Year} hoặc để trống.");
        }

        if (book.Price < 0 || book.Price > MaximumPrice)
            throw new ArgumentException(
                "Giá tiền phải từ 0 đến 9.999.999.999,99.");

        if (decimal.Round(book.Price, 2) != book.Price)
            throw new ArgumentException(
                "Giá tiền chỉ được có tối đa 2 chữ số thập phân.");

        if (book.TotalQuantity < 0)
            throw new ArgumentException(
                "Tổng số lượng không được âm.");
    }
}