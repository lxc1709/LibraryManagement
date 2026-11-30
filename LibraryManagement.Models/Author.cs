namespace LibraryManagement.Models;
public class Author
{
    public int AuthorID { get; set; }
    public string AuthorName { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
