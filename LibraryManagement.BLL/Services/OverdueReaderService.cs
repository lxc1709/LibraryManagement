using System.Collections.Generic;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Models;

namespace LibraryManagement.BLL.Services
{
    public class OverdueReaderService
    {
        private readonly OverdueReaderRepository _overdueReaderRepository;
        private readonly OverdueBorrowRepository _overdueBorrowRepository;

        public OverdueReaderService()
        {
            _overdueReaderRepository = new OverdueReaderRepository();
            _overdueBorrowRepository = new OverdueBorrowRepository();
        }

        // Lấy danh sách độc giả đang có sách quá hạn
        public List<OverdueReader> GetOverdueReaders()
        {
            // Cập nhật trạng thái phiếu mượn trước
            _overdueBorrowRepository.UpdateOverdueStatuses();

            // Sau đó lấy danh sách độc giả quá hạn
            return _overdueReaderRepository.GetOverdueReaders();
        }
    }
}