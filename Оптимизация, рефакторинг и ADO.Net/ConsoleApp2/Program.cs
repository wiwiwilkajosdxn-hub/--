using System;
using Microsoft.Data.Sqlite;
namespace LibraryADO
{
    class Program
    {
        static string connectionString = "Data Source=library.db";
        static void Main()
        {
            InitializeDatabase();
            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ ---");
                Console.WriteLine("1. Добавить книгу (CREATE)");
                Console.WriteLine("2. Показать все книги (READ)");
                Console.WriteLine("3. Обновить книгу (UPDATE)");
                Console.WriteLine("4. Удалить книгу (DELETE)");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddBook(); break;
                    case "2": ReadBooks(); break;
                    case "3": UpdateBook(); break;
                    case "4": DeleteBook(); break;
                    case "0": return;
                }
            }
        }

        static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Books (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Author TEXT
                );";
            command.ExecuteNonQuery();
        }

        static void AddBook()
        {
            Console.Write("Название: ");
            string title = Console.ReadLine();
            Console.Write("Автор: ");
            string author = Console.ReadLine();

            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Books (Title, Author) VALUES (@title, @author)";
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@author", author);

            command.ExecuteNonQuery();
            Console.WriteLine("Книга добавлена!");
        }

        static void ReadBooks()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, Author FROM Books";

            using var reader = command.ExecuteReader();
            Console.WriteLine("ID | Название | Автор");
            Console.WriteLine("-------------------------");
            while (reader.Read())
            {
                Console.WriteLine($"{reader.GetInt32(0)} | {reader.GetString(1)} | {reader.GetString(2)}");
            }
        }

        static void UpdateBook()
        {
            Console.Write("Введите ID книги для изменения: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Console.Write("Новое название: ");
            string title = Console.ReadLine();

            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Books SET Title = @title WHERE Id = @id";
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@id", id);

            int rows = command.ExecuteNonQuery();
            Console.WriteLine(rows > 0 ? "Обновлено!" : "Книга с таким ID не найдена.");
        }

        static void DeleteBook()
        {
            Console.Write("Введите ID книги для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Books WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            int rows = command.ExecuteNonQuery();
            Console.WriteLine(rows > 0 ? "Удалено!" : "Книга с таким ID не найдена.");
        }
    }
}