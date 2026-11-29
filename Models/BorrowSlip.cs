using System;
namespace LibraryManagement.Models
{
    public class BorrowSlip
    {
        public int BorrowId { get; set; }
        public string BorrowCode { get; set; }
        public int ReaderId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
    }
}
