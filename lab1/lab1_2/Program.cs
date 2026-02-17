using System;
using System.Threading;

namespace lab1_2
{
    internal class Program
    {
        static int[] numbers = new int[18];

        static void Main(string[] args)
        {
            Random rand = new Random();

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rand.Next(0, 91);
            }

            Console.WriteLine("Масив:");
            foreach (int n in numbers)
                Console.Write(n + " ");

            Console.WriteLine("\n");

            Thread T0 = new Thread(PrintSquares);
            Thread T1 = new Thread(PrintLessThan50);

            T0.Start();
            T1.Start();

            T0.Join();
            T1.Join();

            Console.ReadKey();
        }

        static void PrintSquares()
        {
            Console.WriteLine("T0: Квадрати елементів:");

            foreach (int n in numbers)
            {
                Console.WriteLine(n + "^2 = " + (n * n));
            }
        }

        static void PrintLessThan50()
        {
            Console.WriteLine("T1: Числа менші 50:");

            foreach (int n in numbers)
            {
                if (n < 50)
                    Console.WriteLine(n);
            }
        }
    }
}
