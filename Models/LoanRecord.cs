using System;

namespace SmartLibrary.Models
{
    public class LoanRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
        public DateTime BorrowedAt { get; set; } = DateTime.Now;
        public DateTime? ReturnedAt { get; set; } = null;
        public DateTime DueDate { get; set; }

        public bool IsReturned => ReturnedAt != null;
        public bool IsOverdue => !IsReturned && DateTime.Now > DueDate;

        public override string ToString()
        {
         var ret = IsReturned ? $"Vraceno {ReturnedAt}" : $"Do: {DueDate}";
         return $"Loan {Id} - Korisnik: {UserId} Knjiga: {BookId} Posudjeno: {BorrowedAt} {ret}";
        }
    }
}