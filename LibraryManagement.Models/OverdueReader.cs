namespace LibraryManagement.Models
{
    public class OverdueReader
    {
        public int ReaderID { get; set; }

        public string ReaderCode => "DG" + ReaderID.ToString("D4");

        public string FullName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public int OverdueBorrowCount { get; set; }

        public int UnreturnedBookCount { get; set; }

        public int MaxOverdueDays { get; set; }
    }
}