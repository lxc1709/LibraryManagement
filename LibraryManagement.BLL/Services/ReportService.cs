
using System;
using System.Data;
using LibraryManagement.DAL.Repositories;

namespace LibraryManagement.BLL.Services
{
    public class ReportService
    {
        private readonly ReportRepository _reportRepository;

        public ReportService()
        {
            _reportRepository = new ReportRepository();
        }

        // 1. Tổng số đầu sách
        public int GetTotalBooks()
        {
            return _reportRepository.GetTotalBooks();
        }

        // 2. Tổng số bản sách
        public int GetTotalBookCopies()
        {
            return _reportRepository.GetTotalBookCopies();
        }

        // 3. Tổng số độc giả
        public int GetTotalReaders()
        {
            return _reportRepository.GetTotalReaders();
        }

        // 4. Số phiếu đang mượn
        public int GetBorrowingCount()
        {
            return _reportRepository.GetBorrowingCount();
        }

        // 5. Số phiếu quá hạn
        public int GetOverdueCount()
        {
            return _reportRepository.GetOverdueCount();
        }

        // 6. Top 10 sách được mượn nhiều nhất
        public DataTable GetMostBorrowedBooks()
        {
            return _reportRepository.GetMostBorrowedBooks();
        }

        // 7. Tổng số bản sách còn lại
        public int GetAvailableBookCopies()
        {
            return _reportRepository.GetAvailableBookCopies();
        }
    }
}
