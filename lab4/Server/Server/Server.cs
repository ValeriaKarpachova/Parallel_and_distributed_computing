using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        Console.Write("Введіть число сервера: ");
        double serverNumber;

        while (!double.TryParse(Console.ReadLine(), out serverNumber))
        {
            Console.Write("Невірний формат. Введіть число ще раз: ");
        }

        Console.WriteLine($"Число сервера: {serverNumber}");

        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("Сервер запущено. Очікування підключення клієнта на порту 5000...\n");

        while (true)
        {
            using TcpClient client = listener.AcceptTcpClient();
            Console.WriteLine("Клієнт підключився.");

            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[256];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string receivedData = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            if (!double.TryParse(receivedData, out double clientNumber))
            {
                Console.WriteLine($"Отримано некоректні дані: {receivedData}");
                continue;
            }

            Console.WriteLine($"Отримано число від клієнта: {clientNumber}");

            double result;
            string reason;

            if (clientNumber > serverNumber)
            {
                result = serverNumber;
                reason = $"{clientNumber} > {serverNumber} - повертаємо число СЕРВЕРА";
            }
            else
            {
                result = clientNumber;
                reason = $"{clientNumber} <= {serverNumber} - повертаємо число КЛІЄНТА";
            }

            Console.WriteLine($"Результат: {reason}");
            Console.WriteLine($"Відправляємо клієнту: {result}\n");

            byte[] response = Encoding.UTF8.GetBytes(result.ToString());
            stream.Write(response, 0, response.Length);
        }
    }
}
