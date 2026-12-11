namespace LibraryManagement.Models;

public class ReturnHistory
{
    public int HistoryID { get; set; }

    public int BorrowID { get; set; }

    public string ReaderName { get; set; } = "";

    public string BookTitle { get; set; } = "";

    public int ReturnQuantity { get; set; }

    public DateTime ReturnDate { get; set; }

    public int OverdueDays { get; set; }

    public string ReturnStatus =>
        OverdueDays > 0 ? "Trả quá hạn" : "Trả đúng hạn";
}