using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace LibraryClient
{
    class Program
    {
        private const int Port = 8888;

        static void Main()
        {
            Console.WriteLine("=== КЛИЕНТ БИБЛИОТЕКИ (TCP) ===");
            Thread.Sleep(500); // Даем серверу время на старт

            try
            {
                using TcpClient client = new TcpClient();
                client.Connect("127.0.0.1", Port);
                Console.WriteLine("Подключение УСПЕШНО!\n");

                using NetworkStream stream = client.GetStream();
                using var reader = new System.IO.StreamReader(stream, Encoding.UTF8);
                using var writer = new System.IO.StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                string[] commands = { "LIST", "ADD|Идиот|Достоевский", "ISSUE|2", "LIST" };

                foreach (var cmd in commands)
                {
                    Console.WriteLine($"Отправлено: {cmd}");
                    writer.WriteLine(cmd);
                    string? response = reader.ReadLine();
                    Console.WriteLine($"Ответ:\n{response}\n");
                }

                Console.WriteLine("Тестирование завершено!");
                Thread.Sleep(3000); // Оставляем окно открытым на 3 сек для скриншота
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА: {ex.Message}");
                Thread.Sleep(5000);
            }
        }
    }
}