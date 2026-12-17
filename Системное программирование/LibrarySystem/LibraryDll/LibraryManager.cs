using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryDll
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsIssued { get; set; }

        public override string ToString() =>
            $"[{Id}] {Title} — {Author} ({(IsIssued ? "выдана" : "свободна")})";
    }

    public class LibraryManager
    {
        private readonly List<Book> _books = new();
        private readonly object _lock = new object(); // для синхронизации потоков
        private int _nextId = 1;

        public LibraryManager()
        {
            // начальные данные
            AddBook("Война и мир", "Толстой");
            AddBook("Преступление и наказание", "Достоевский");
            AddBook("Мастер и Маргарита", "Булгаков");
        }

        public Book AddBook(string title, string author)
        {
            lock (_lock)
            {
                var book = new Book { Id = _nextId++, Title = title, Author = author };
                _books.Add(book);
                return book;
            }
        }

        public List<Book> GetAll()
        {
            lock (_lock)
            {
                return _books.ToList();
            }
        }

        public Book FindById(int id)
        {
            lock (_lock)
            {
                return _books.FirstOrDefault(b => b.Id == id);
            }
        }

        public bool IssueBook(int id)
        {
            lock (_lock)
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book == null || book.IsIssued) return false;
                book.IsIssued = true;
                return true;
            }
        }

        public bool ReturnBook(int id)
        {
            lock (_lock)
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book == null || !book.IsIssued) return false;
                book.IsIssued = false;
                return true;
            }
        }
    }
}