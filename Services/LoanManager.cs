using System;
using System.Collections.Generic;
using System.Linq;
using SmartLibrary.Models;

namespace SmartLibrary.Services
{
    public class LoanManager
    {
        private readonly List<LoanRecord> _loans = new();
        private readonly InventoryManager _inventory;
        private readonly UserManager _users;
        private readonly TimeSpan _defaultLoanPeriod = TimeSpan.FromDays(14);
        private readonly decimal _finePerDay = 1m; 

        public LoanManager(InventoryManager inventory, UserManager users)
        {
         _inventory = inventory;
         _users = users;
        }

        public LoanRecord Borrow(Guid userId, Guid bookId)
        {
         var user = _users.GetAll().FirstOrDefault(u => u.Id == userId) ?? throw new KeyNotFoundException("Korisnik nije pronadjen");
         if (!_inventory.IsAvailable(bookId)) throw new InvalidOperationException("Knjiga nije dostupna");

         var due = DateTime.Now.Add(_defaultLoanPeriod);
         var record = new LoanRecord { UserId = userId, BookId = bookId, DueDate = due, BorrowedAt = DateTime.Now };
            _loans.Add(record);
            _inventory.ChangeCopies(bookId, -1);
         return record;
        }

        public void ReturnBook(Guid loanId)
        {
         var loan = _loans.FirstOrDefault(l => l.Id == loanId) ?? throw new KeyNotFoundException("Posudba nije pronadjena");
         if (loan.IsReturned) throw new InvalidOperationException("Vec vraceno");
         loan.ReturnedAt = DateTime.Now;
         _inventory.ChangeCopies(loan.BookId, +1);
        }

        public decimal CalculateFine(LoanRecord loan)
        {
            if (!loan.IsOverdue) return 0;
            var overdueDays = (DateTime.Now - loan.DueDate).Days;
            if (overdueDays <= 0) return 0;
            return overdueDays * _finePerDay;
        }

        public IEnumerable<LoanRecord> GetAll() => _loans;
        public IEnumerable<LoanRecord> GetByUser(Guid userId) => _loans.Where(l => l.UserId == userId);
    }
}
