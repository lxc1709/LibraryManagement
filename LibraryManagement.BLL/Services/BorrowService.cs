using System;
using System.Collections.Generic;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Models;

namespace LibraryManagement.BLL.Services
{
    public class BorrowService
    {
        private readonly BorrowRepository _borrowRepository;
        private readonly OverdueBorrowRepository _overdueBorrowRepository;

        public BorrowService()
        {
            _borrowRepository = new BorrowRepository();
            _overdueBorrowRepository = new OverdueBorrowRepository();
        }

        // 1. Lấy danh sách phiếu mượn
        // Tự động cập nhật trạng thái quá hạn trước khi lấy dữ liệu.
        public List<Borrow> GetAllBorrows()
        {
            _overdueBorrowRepository.UpdateOverdueStatuses();

            return _borrowRepository.GetAll();
        }

        // 2. Lấy chi tiết phiếu mượn
        public List<BorrowDetail> GetBorrowDetails(int borrowID)
        {
            if (borrowID <= 0)
                throw new ArgumentException("Mã phiếu mượn không hợp lệ.");

            return _borrowRepository.GetDetails(borrowID);
        }

        // 3. Tạo phiếu mượn
        public int CreateBorrow(Borrow borrow)
        {
            ArgumentNullException.ThrowIfNull(borrow);

            if (borrow.ReaderID <= 0)
                throw new ArgumentException("Vui lòng chọn độc giả hợp lệ.");

            if (borrow.AccountID <= 0)
                throw new ArgumentException("Tài khoản nhân viên không hợp lệ.");

            if (borrow.DueDate.Date < DateTime.Today)
                throw new ArgumentException("Hạn trả không được trước ngày mượn.");

            if (borrow.Details == null || borrow.Details.Count == 0)
                throw new ArgumentException("Phiếu mượn phải có ít nhất một cuốn sách.");

            // Cập nhật trạng thái quá hạn trước khi kiểm tra.
            _overdueBorrowRepository.UpdateOverdueStatuses();

            // Không cho độc giả còn sách quá hạn lập phiếu mới.
            if (_overdueBorrowRepository.HasOverdueBooks(borrow.ReaderID))
            {
                throw new InvalidOperationException(
                    "Độc giả hiện đang có sách quá hạn chưa trả.\n" +
                    "Vui lòng trả hết sách quá hạn trước khi lập phiếu mượn mới."
                );
            }

            return _borrowRepository.CreateBorrow(
                borrow.ReaderID,
                borrow.AccountID,
                borrow.DueDate,
                borrow.Details
            );
        }

        // 4. Trả sách
        public bool ReturnBook(int borrowDetailID, int returnQuantity)
        {
            if (borrowDetailID <= 0)
                throw new ArgumentException("Mã chi tiết phiếu mượn không hợp lệ.");

            if (returnQuantity <= 0)
                throw new ArgumentException("Số lượng sách trả phải lớn hơn 0.");

            return _borrowRepository.ReturnBook(
                borrowDetailID,
                returnQuantity
            );
        }

        // 5. Hủy phiếu mượn
        public bool CancelBorrow(int borrowID)
        {
            if (borrowID <= 0)
                throw new ArgumentException("Mã phiếu mượn không hợp lệ.");

            return _borrowRepository.CancelBorrow(borrowID);
        }
    }
}