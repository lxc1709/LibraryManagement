using System.Data;
using LibraryManagement.DAL;
using LibraryManagement.Models;

namespace LibraryManagement.BLL;

public class AuthorService
{
    private readonly AuthorDAL _authorDAL = new();

    public DataTable GetAll(string keyword = "")
        => _authorDAL.GetAll(keyword.Trim());

    public void Add(Author author)
    {
        Validate(author);
        _authorDAL.Add(author);
    }

    public void Update(Author author)
    {
        if (author.AuthorID <= 0)
            throw new ArgumentException("Hãy chọn tác giả cần sửa.");

        Validate(author);
        _authorDAL.Update(author);
    }

    public void Delete(int authorId)
    {
        if (authorId <= 0)
            throw new ArgumentException("Hãy chọn tác giả cần xóa.");

        _authorDAL.Delete(authorId);
    }

    public void SetActive(int authorId, bool isActive)
    {
        if (authorId <= 0)
            throw new ArgumentException("Hãy chọn tác giả.");

        _authorDAL.SetActive(authorId, isActive);
    }

    private static void Validate(Author author)
    {
        author.AuthorName = author.AuthorName?.Trim() ?? "";
        author.Description = string.IsNullOrWhiteSpace(author.Description)
            ? null
            : author.Description.Trim();

        if (author.AuthorName.Length == 0)
            throw new ArgumentException("Tên tác giả không được để trống.");

        if (author.AuthorName.Length > 100)
            throw new ArgumentException("Tên tác giả không được vượt quá 100 ký tự.");

        if (author.Description?.Length > 500)
            throw new ArgumentException("Mô tả không được vượt quá 500 ký tự.");
    }
}