using System;
using System.Collections.Generic;
using System.Linq;
using SmartLibrary.Models;

namespace SmartLibrary.Services
{
public class InventoryManager
    {
    private readonly List<Book> _books = new();

    public IEnumerable<Book> GetAll() => _books;

        public Book AddBook(string title, string author, string genre, int copies = 1)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Naslov potreban");
            if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Autor potreban");
            if (copies < 1) throw new ArgumentException("Broj kopija mora biti >= 1");
            var b = new Book { Title = title.Trim(), Author = author.Trim(), Genre = genre?.Trim() ?? "Nepoznat", Copies = copies };
            _books.Add(b);
            return b; }
        

        public void UpdateBook(Guid id, string title = null, string author = null, string genre = null, int? copies = null)
        {
         var b = _books.FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException("Knjiga nije pronadjena");
         if (!string.IsNullOrWhiteSpace(title)) b.Title = title.Trim();
         if (!string.IsNullOrWhiteSpace(author)) b.Author = author.Trim();
         if (!string.IsNullOrWhiteSpace(genre)) b.Genre = genre.Trim();
            if (copies.HasValue)
            {
                if (copies.Value < 0) throw new ArgumentException("Broj kopija ne moze biti negativan");
                b.Copies = copies.Value;
            }          
        }

        public void DeleteBook(Guid id)
        {
         var b = _books.FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException("Knjiga nije pronadjena");
         _books.Remove(b);
        }

        public IEnumerable<Book> Search(string title = null, string author = null, string genre = null)
        {
            return _books.Where(b =>
            (string.IsNullOrWhiteSpace(title) || b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(author) || b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(genre) || b.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase))); }
        public bool IsAvailable(Guid bookId) => _books.FirstOrDefault(b => b.Id == bookId)?.Copies > 0;

        public void ChangeCopies(Guid bookId, int delta)
        {
            var b = _books.FirstOrDefault(x => x.Id == bookId) ?? throw new KeyNotFoundException("Knjiga nije pronadjena");
            if (b.Copies + delta < 0) throw new InvalidOperationException("Nema dovoljno kopija");
            b.Copies += delta;
        }
    }
}
