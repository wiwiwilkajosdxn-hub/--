using System;
using System.Collections.Generic;

// Абстрактный базовый класс
public abstract class LibraryItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsIssued { get; protected set; }

    protected LibraryItem(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public virtual void Issue()
    {
        if (IsIssued) throw new InvalidOperationException("Уже выдана");
        IsIssued = true;
    }

    public virtual void Return()
    {
        IsIssued = false;
    }

    public abstract string GetInfo();
}

// Класс Книга
public class Book : LibraryItem
{
    public string Author { get; set; }

    public Book(int id, string title, string author) : base(id, title)
    {
        Author = author;
    }

    public override string GetInfo() =>
        $"Книга: {Title}, автор {Author}, {(IsIssued ? "выдана" : "свободна")}";
}

// Класс Журнал
public class Magazine : LibraryItem
{
    public int IssueNumber { get; set; }

    public Magazine(int id, string title, int issue) : base(id, title)
    {
        IssueNumber = issue;
    }

    public override string GetInfo() =>
        $"Журнал: {Title}, №{IssueNumber}, {(IsIssued ? "выдан" : "свободен")}";
}

// Класс Читатель
public class Reader
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Reader(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

// Фабрика (паттерн Factory)
public static class ItemFactory
{
    public static LibraryItem Create(string type, int id, string title, string extra)
    {
        switch (type.ToLower())
        {
            case "book":
                return new Book(id, title, extra);
            case "magazine":
                if (!int.TryParse(extra, out var issue))
                    throw new ArgumentException("Номер журнала должен быть числом");
                return new Magazine(id, title, issue);
            default:
                throw new ArgumentException("Неизвестный тип: " + type);
        }
    }
}

// Репозиторий (паттерн Singleton)
public sealed class LibraryRepository
{
    private static LibraryRepository _instance;
    private static readonly object _lock = new object();

    public List<LibraryItem> Items { get; } = new List<LibraryItem>();
    public List<Reader> Readers { get; } = new List<Reader>();

    private LibraryRepository() { }

    public static LibraryRepository Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance == null)
                    _instance = new LibraryRepository();
                return _instance;
            }
        }
    }
}

// Сервис email
public class EmailService
{
    public void SendEmail(string to, string text) =>
        Console.WriteLine($"Email to {to}: {text}");
}

// Интерфейс уведомлений
public interface INotifier
{
    void Notify(string readerName, string message);
}

// Адаптер (паттерн Adapter)
public class EmailNotifierAdapter : INotifier
{
    private readonly EmailService _email = new EmailService();

    public void Notify(string readerName, string message)
    {
        _email.SendEmail(readerName + "@lib.ru", message);
    }
}

// Базовый декоратор (паттерн Decorator)
public abstract class ItemDecorator : LibraryItem
{
    protected readonly LibraryItem _inner;

    protected ItemDecorator(LibraryItem inner) : base(inner.Id, inner.Title)
    {
        _inner = inner;
    }

    public override void Issue()
    {
        _inner.Issue();
        IsIssued = _inner.IsIssued;
    }

    public override void Return()
    {
        _inner.Return();
        IsIssued = _inner.IsIssued;
    }

    public override string GetInfo() => _inner.GetInfo();
}

// Конкретный декоратор - резервирование
public class ReservedItem : ItemDecorator
{
    public string ReservedBy { get; set; }

    public ReservedItem(LibraryItem inner, string reservedBy) : base(inner)
    {
        ReservedBy = reservedBy;
    }

    public override string GetInfo() =>
        _inner.GetInfo() + $" [зарезервирована: {ReservedBy}]";
}

// Точка входа
public class Program
{
    static void Main()
    {
        var repo = LibraryRepository.Instance;

        var book = ItemFactory.Create("book", 1, "Война и мир", "Толстой");
        var mag = ItemFactory.Create("magazine", 2, "Наука", "12");

        repo.Items.Add(book);
        repo.Items.Add(mag);

        foreach (var item in repo.Items)
            Console.WriteLine(item.GetInfo());

        book.Issue();
        Console.WriteLine(book.GetInfo());

        try { book.Issue(); }
        catch (InvalidOperationException ex) { Console.WriteLine("Ошибка: " + ex.Message); }

        var reserved = new ReservedItem(mag, "Иванов");
        Console.WriteLine(reserved.GetInfo());

        reserved.Issue();
        Console.WriteLine(reserved.GetInfo());

        INotifier notifier = new EmailNotifierAdapter();
        notifier.Notify("ivanov", "Ваша книга выдана");

        Console.ReadLine();
    }
}