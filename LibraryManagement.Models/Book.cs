namespace LibraryManagement.Models;
public class Book
{
    public int BookID { get; set; }
    public string BookName { get; set; } = "";
    public int AuthorID { get; set; }
    public int CategoryID { get; set; }
    public int PublisherID { get; set; }
    public int? PublishYear { get; set; }
    public decimal Price { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public bool IsActive { get; set; } = true;
}
