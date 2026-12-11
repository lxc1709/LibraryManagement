using System.Data;
using LibraryManagement.DAL;
using LibraryManagement.Models;

namespace LibraryManagement.BLL;

public class PublisherService
{
    private readonly PublisherDAL _publisherDAL = new();

    public DataTable GetAll(string keyword = "")
    {
        return _publisherDAL.GetAll(keyword.Trim());
    }

    public void Add(Publisher publisher)
    {
        Validate(publisher);
        _publisherDAL.Add(publisher);
    }

    public void Update(Publisher publisher)
    {
        if (publisher.PublisherID <= 0)
            throw new ArgumentException(
                "Hãy chọn nhà xuất bản cần sửa.");

        Validate(publisher);
        _publisherDAL.Update(publisher);
    }

    public void Delete(int publisherId)
    {
        if (publisherId <= 0)
            throw new ArgumentException(
                "Hãy chọn nhà xuất bản cần xóa.");

        _publisherDAL.Delete(publisherId);
    }

    public void SetActive(int publisherId, bool isActive)
    {
        if (publisherId <= 0)
            throw new ArgumentException(
                "Hãy chọn nhà xuất bản.");

        _publisherDAL.SetActive(publisherId, isActive);
    }

    private static void Validate(Publisher publisher)
    {
        publisher.PublisherName =
            publisher.PublisherName?.Trim() ?? "";

        publisher.Address =
            string.IsNullOrWhiteSpace(publisher.Address)
                ? null
                : publisher.Address.Trim();

        publisher.Phone =
            string.IsNullOrWhiteSpace(publisher.Phone)
                ? null
                : publisher.Phone.Trim();

        if (publisher.PublisherName.Length == 0)
            throw new ArgumentException(
                "Tên nhà xuất bản không được để trống.");

        if (publisher.PublisherName.Length > 150)
            throw new ArgumentException(
                "Tên nhà xuất bản không được vượt quá 150 ký tự.");

        if (publisher.Address?.Length > 250)
            throw new ArgumentException(
                "Địa chỉ không được vượt quá 250 ký tự.");

        if (publisher.Phone?.Length > 20)
            throw new ArgumentException(
                "Số điện thoại không được vượt quá 20 ký tự.");
    }
}