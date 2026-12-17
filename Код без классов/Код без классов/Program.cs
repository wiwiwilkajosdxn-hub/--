using System;

public class Program
{
    static int[] bookIds = new int[100];
    static string[] bookTitles = new string[100];
    static bool[] bookIssued = new bool[100];
    static int bookCount = 0;

    static void Main()
    {
        AddBook(1, "Война и мир");
        AddBook(2, "Преступление и наказание");
        AddBook(3, "Мастер и Маргарита");
        AddBook(4, "Тихий Дон");
        AddBook(5, "Отцы и дети");

        Console.WriteLine("Линейный поиск 'Тихий Дон': индекс " + LinearSearch("Тихий Дон"));
        SortByTitle();
        Console.WriteLine("Бинарный поиск 'Тихий Дон': индекс " + BinarySearch("Тихий Дон"));

        IssueBook(2);
        PrintBooks();
        Console.ReadKey();
    }

    static void AddBook(int id, string title)
    {
        bookIds[bookCount] = id;
        bookTitles[bookCount] = title;
        bookIssued[bookCount] = false;
        bookCount++;
    }

    static int LinearSearch(string title)
    {
        for (int i = 0; i < bookCount; i++)
            if (bookTitles[i] == title) return i;
        return -1;
    }

    static void SortByTitle()
    {
        for (int i = 0; i < bookCount - 1; i++)
            for (int j = 0; j < bookCount - 1 - i; j++)
                if (string.Compare(bookTitles[j], bookTitles[j + 1]) > 0)
                {
                    string t = bookTitles[j]; bookTitles[j] = bookTitles[j + 1]; bookTitles[j + 1] = t;
                    int ti = bookIds[j]; bookIds[j] = bookIds[j + 1]; bookIds[j + 1] = ti;
                    bool tb = bookIssued[j]; bookIssued[j] = bookIssued[j + 1]; bookIssued[j + 1] = tb;
                }
    }

    static int BinarySearch(string title)
    {
        int l = 0, r = bookCount - 1;
        while (l <= r)
        {
            int m = (l + r) / 2;
            int cmp = string.Compare(bookTitles[m], title);
            if (cmp == 0) return m;
            if (cmp < 0) l = m + 1; else r = m - 1;
        }
        return -1;
    }

    static void IssueBook(int id)
    {
        for (int i = 0; i < bookCount; i++)
            if (bookIds[i] == id)
            {
                if (bookIssued[i]) { Console.WriteLine("Книга уже выдана"); return; }
                bookIssued[i] = true;
                Console.WriteLine("Книга выдана: " + bookTitles[i]);
                return;
            }
        Console.WriteLine("Книга не найдена");
    }

    static void PrintBooks()
    {
        for (int i = 0; i < bookCount; i++)
            Console.WriteLine(bookIds[i] + " | " + bookTitles[i] + " | " + (bookIssued[i] ? "выдана" : "свободна"));
    }
}