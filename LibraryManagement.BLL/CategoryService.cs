using System.Data;
using LibraryManagement.DAL;
using LibraryManagement.Models;

namespace LibraryManagement.BLL;

public class CategoryService
{
    private readonly CategoryDAL _categoryDAL = new();

    public DataTable GetAll(string keyword = "")
        => _categoryDAL.GetAll(keyword.Trim());

    public void Add(Category category)
    {
        Validate(category);
        _categoryDAL.Add(category);
    }

    public void Update(Category category)
    {
        if (category.CategoryID <= 0)
            throw new ArgumentException("Hãy chọn thể loại cần sửa.");

        Validate(category);
        _categoryDAL.Update(category);
    }

    public void Delete(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentException("Hãy chọn thể loại cần xóa.");

        _categoryDAL.Delete(categoryId);
    }

    public void SetActive(int categoryId, bool isActive)
    {
        if (categoryId <= 0)
            throw new ArgumentException("Hãy chọn thể loại.");

        _categoryDAL.SetActive(categoryId, isActive);
    }

    private static void Validate(Category category)
    {
        category.CategoryName = category.CategoryName?.Trim() ?? "";
        category.Description = string.IsNullOrWhiteSpace(category.Description)
            ? null
            : category.Description.Trim();

        if (category.CategoryName.Length == 0)
            throw new ArgumentException("Tên thể loại không được để trống.");

        if (category.CategoryName.Length > 100)
            throw new ArgumentException("Tên thể loại không được vượt quá 100 ký tự.");

        if (category.Description?.Length > 500)
            throw new ArgumentException("Mô tả không được vượt quá 500 ký tự.");
    }
}