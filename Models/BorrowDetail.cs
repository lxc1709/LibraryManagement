using System;
namespace LibraryManagement.Models
{
    public class BorrowDetail
    {
        public int BorrowDetailId { get; set; }
        public int BorrowId { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; }
        public int ReturnedQuantity { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
