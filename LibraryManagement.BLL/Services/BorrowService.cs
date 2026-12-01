
using System;
using System.Collections.Generic;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Models;

namespace LibraryManagement.BLL.Services
{
    public class BorrowService
    {
        private readonly BorrowRepository _borrowRepository;

        public BorrowService()
        {
            _borrowRepository = new BorrowRepository();
        }

        // 1. Lấy danh sách phiếu mượn
        public List<Borrow> GetAllBorrows()
        {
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
