using System;
using System.Collections.Generic;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Models;

namespace LibraryManagement.BLL.Services
{
    public class ReturnHistoryService
    {
        private readonly ReturnHistoryRepository _repository;

        public ReturnHistoryService()
        {
            _repository = new ReturnHistoryRepository();
        }

        public List<ReturnHistory> GetByBorrowID(int borrowID)
        {
            if (borrowID <= 0)
            {
                throw new ArgumentException(
                    "Mã phiếu mượn không hợp lệ.");
            }

            return _repository.GetByBorrowID(borrowID);
        }
    }
}