using System;

namespace SmartLibrary.Models
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Copies { get; set; } = 1; // broj kopija

        public override string ToString() => $"{Title} by {Author} [{Genre}] - broj kopija: {Copies} - {Id}";
    }
}
