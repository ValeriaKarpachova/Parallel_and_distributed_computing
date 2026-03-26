using System;
using System.Threading;
using System.Diagnostics;

namespace lab3
{
    class Program
    {
        static int[,] CreateMatrix(int n)
        {
            Random rnd = new Random();
            int[,] m = new int[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    m[i, j] = rnd.Next(-10, 11);

            return m;
        }

        static int[,] AddMatrix(int[,] A, int[,] B, int P)
        {
            int n = A.GetLength(0);
            int[,] result = new int[n, n];

            Thread[] threads = new Thread[P];

            for (int t = 0; t < P; t++)
            {
                int start = t * n / P;
                int end = (t + 1) * n / P;

                threads[t] = new Thread(() =>
                {
                    for (int i = start; i < end; i++)
                        for (int j = 0; j < n; j++)
                            result[i, j] = A[i, j] + B[i, j];
                });

                threads[t].Start();
            }

            foreach (var th in threads)
                th.Join();

            return result;
        }

        static int[,] MultiplyMatrix(int[,] A, int[,] B, int P)
        {
            int n = A.GetLength(0);
            int[,] result = new int[n, n];

            Thread[] threads = new Thread[P];

            for (int t = 0; t < P; t++)
            {
                int start = t * n / P;
                int end = (t + 1) * n / P;

                threads[t] = new Thread(() =>
                {
                    for (int i = start; i < end; i++)
                        for (int j = 0; j < n; j++)
                            for (int k = 0; k < n; k++)
                                result[i, j] += A[i, k] * B[k, j];
                });

                threads[t].Start();
            }

            foreach (var th in threads)
                th.Join();

            return result;
        }

        static void Main(string[] args)
        {
            Console.Write("Введіть розмірність матриці N: ");
            int N = int.Parse(Console.ReadLine());

            Console.Write("Введіть кількість потоків P: ");
            int P = int.Parse(Console.ReadLine());

            int[,] M1 = CreateMatrix(N);
            int[,] M2 = CreateMatrix(N);
            int[,] M3 = CreateMatrix(N);
            int[,] M4 = CreateMatrix(N);
            int[,] M5 = CreateMatrix(N);
            int[,] M6 = CreateMatrix(N);

            Stopwatch sw = new Stopwatch();
            sw.Start();

            int[,] S1 = AddMatrix(M1, M2, P);
            int[,] S2 = AddMatrix(M3, M4, P);
            int[,] S3 = AddMatrix(M5, M6, P);

            int[,] R1 = MultiplyMatrix(S1, S2, P);
            int[,] R = MultiplyMatrix(R1, S3, P);

            sw.Stop();

            Console.WriteLine("Час виконання: " + sw.ElapsedMilliseconds + " ms");
            Console.ReadKey();
        }
    }
}