using System;
using System.ServiceModel;
using CurrencyService;

namespace CurrencyHost
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== WCF Currency Service Host ===");

            try
            {
                using (ServiceHost host = new ServiceHost(typeof(CurrencyServiceImpl)))
                {
                    host.Open();
                    Console.WriteLine("Служба успішно запущена!");
                    Console.WriteLine("URL: http://localhost:8100/CurrencyService");
                    Console.WriteLine("Натисніть Enter для зупинки служби...");
                    Console.ReadLine();
                }
            }
            catch (AddressAccessDeniedException)
            {
                Console.WriteLine("\n[ПОМИЛКА] Немає прав для відкриття порту!");
                Console.WriteLine("Запустіть програму від імені адміністратора.");
                Console.ReadLine();
            }
            catch (AddressAlreadyInUseException)
            {
                Console.WriteLine("\n[ПОМИЛКА] Порт 8100 вже зайнятий!");
                Console.WriteLine("Закрийте інший процес або змініть порт в App.config.");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n[ПОМИЛКА] " + ex.GetType().Name);
                Console.WriteLine(ex.Message);
                if (ex.InnerException != null)
                    Console.WriteLine("Деталі: " + ex.InnerException.Message);
                Console.ReadLine();
            }
        }
    }
}