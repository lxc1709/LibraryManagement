namespace LibraryManagement.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string BookCode { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public int PublishYear { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
    }
}
