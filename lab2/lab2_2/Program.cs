using System;
using System.Threading;

namespace lab2_2
{
    class Program
    {
        static int N = 30;

        static Semaphore S1 = new Semaphore(0, 1);
        static Semaphore S2 = new Semaphore(0, 1);
        static Semaphore S3 = new Semaphore(0, 1);
        static Semaphore S4 = new Semaphore(0, 1);

        static double[] X = new double[N];
        static double[] Y = new double[N];
        static double[] Q = new double[N];

        static void Main()
        {
            Thread T0 = new Thread(() => {
                for (int i = 0; i < N; i++)
                {
                    X[i] = 1;
                }
                Console.WriteLine("T0 завершив ініціалізацію X");
                S1.Release();
            });
            
            Thread T1 = new Thread(() => {
                for (int i = 0; i < N; i++)
                {
                    Y[i] = i + 1;
                }
                Console.WriteLine("T1 завершив ініціалізацію Y");
                S2.Release();
            });
            
            Thread T2 = new Thread(() => {
                S1.WaitOne();
                for (int i = 0; i < N; i++)
                {
                    X[i] *= 5;
                }
                Console.WriteLine("T2 порахував 5Х");
                S3.Release();
            });

            Thread T3 = new Thread(() => {
                S2.WaitOne();
                for (int i = 0; i < N; i++)
                {
                    Y[i] *= 2;
                }
                Console.WriteLine("T3 порахував 2Y");
                S4.Release();
            });

            Thread T4 = new Thread(() => {
                S3.WaitOne();
                S4.WaitOne();
                Console.WriteLine("Q = ");
                for (int i = 0; i < N; i++)
                {
                    Q[i] = X[i] + Y[i];
                    Console.Write(Q[i] + " ");
                }
            });

            T0.Start();
            T1.Start();
            T2.Start();
            T3.Start();
            T4.Start();
            T0.Join();
            T1.Join();
            T2.Join();
            T3.Join();
            T4.Join();

            Console.ReadKey();
        }
    }
}
