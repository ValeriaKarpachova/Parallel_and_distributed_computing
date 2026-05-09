using System;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        Console.Write("Введіть IP-адресу сервера (Enter = 127.0.0.1): ");
        string input = Console.ReadLine()?.Trim();
        string serverIp = string.IsNullOrEmpty(input) ? "127.0.0.1" : input;

        Console.Write("Введіть своє число: ");
        double clientNumber;

        while (!double.TryParse(Console.ReadLine(), out clientNumber))
        {
            Console.Write("Невірний формат. Введіть число ще раз: ");
        }

        try
        {
            using TcpClient client = new TcpClient(serverIp, 5000);
            Console.WriteLine($"\nПідключено до сервера {serverIp}:5000");

            NetworkStream stream = client.GetStream();

            byte[] data = Encoding.UTF8.GetBytes(clientNumber.ToString());
            stream.Write(data, 0, data.Length);
            Console.WriteLine($"Відправлено на сервер: {clientNumber}");

            byte[] buffer = new byte[256];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine($"\n--- Відповідь від сервера ---");
            Console.WriteLine($"Отримане число: {response}");

            if (double.TryParse(response, out double result))
            {
                if (result == clientNumber)
                    Console.WriteLine("Пояснення: ваше число менше або рівне числу сервера - повернуто ВАШЕ число.");
                else
                    Console.WriteLine("Пояснення: ваше число більше за число сервера - повернуто число СЕРВЕРА.");
            }
        }
        catch (SocketException ex)
        {
            Console.WriteLine($"Помилка з'єднання: {ex.Message}");
            Console.WriteLine("Переконайтесь, що сервер запущено.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }
}