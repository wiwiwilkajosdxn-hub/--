using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using LibraryDll;

namespace LibraryServer
{
    class Program
    {
        private const int Port = 8888;
        private static readonly LibraryManager Manager = new LibraryManager();

        static void Main()
        {
            Console.WriteLine("=== СЕРВЕР БИБЛИОТЕКИ (TCP) ===");

            // 1. Демонстрация DLL
            var asm = System.Reflection.Assembly.LoadFrom("LibraryDll.dll");
            Console.WriteLine($"[DLL] Загружена сборка: {asm.GetName().Name}, версия {asm.GetName().Version}");

            // 2. Демонстрация потока
            var monitorThread = new Thread(() =>
            {
                for (int i = 1; i <= 3; i++)
                {
                    Thread.Sleep(800);
                    Console.WriteLine($"[ПОТОК] Мониторинг: книг в фонде = {Manager.GetAll().Count}");
                }
            });
            monitorThread.IsBackground = true;
            monitorThread.Start();

            // 3. Запуск сервера (TCP)
            TcpListener listener = new TcpListener(IPAddress.Loopback, Port);
            listener.Start();
            Console.WriteLine($"Ожидание клиента на порту {Port}...\n");

            using TcpClient client = listener.AcceptTcpClient();
            Console.WriteLine("[СЕРВЕР] Клиент подключился!");

            using NetworkStream stream = client.GetStream();
            using var reader = new System.IO.StreamReader(stream, Encoding.UTF8);
            using var writer = new System.IO.StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine($"[СЕРВЕР] Запрос: {line}");
                writer.WriteLine(ProcessRequest(line));
            }

            Console.WriteLine("\n[СЕРВЕР] Работа завершена.");
        }

        private static string ProcessRequest(string request)
        {
            var parts = request.Split('|');
            string cmd = parts[0].ToUpper();

            switch (cmd)
            {
                case "LIST":
                    var all = Manager.GetAll();
                    return all.Count == 0 ? "Список пуст." : string.Join("\n", all);
                case "ADD":
                    if (parts.Length < 3) return "ОШИБКА: формат ADD|Название|Автор";
                    return $"УСПЕХ: добавлена книга {Manager.AddBook(parts[1], parts[2])}";
                case "ISSUE":
                    if (parts.Length < 2 || !int.TryParse(parts[1], out int id)) return "ОШИБКА: формат ISSUE|id";
                    return Manager.IssueBook(id) ? $"УСПЕХ: книга {id} выдана" : $"ОШИБКА: книга {id} не найдена или выдана";
                default:
                    return "ОШИБКА: неизвестная команда.";
            }
        }
    }
}