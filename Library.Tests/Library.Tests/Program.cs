using System;

public class Program
{
    public static int[] bookIds = new int[100];
    public static string[] bookTitles = new string[100];
    public static bool[] bookIssued = new bool[100];
    public static int bookCount = 0;

    public static void AddBook(int id, string title)
    {
        bookIds[bookCount] = id;
        bookTitles[bookCount] = title;
        bookIssued[bookCount] = false;
        bookCount++;
    }

    public static int LinearSearch(string title)
    {
        for (int i = 0; i < bookCount; i++)
            if (bookTitles[i] == title) return i;
        return -1;
    }

    public static void SortByTitle()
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

    public static int BinarySearch(string title)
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

    public static void IssueBook(int id)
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

    public static void PrintBooks()
    {
        for (int i = 0; i < bookCount; i++)
            Console.WriteLine(bookIds[i] + " | " + bookTitles[i] + " | " + (bookIssued[i] ? "выдана" : "свободна"));
    }
}