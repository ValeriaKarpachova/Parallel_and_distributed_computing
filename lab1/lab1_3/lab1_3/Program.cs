using System;
using System.Threading;

class Program
{
    static double[] X;
    static double[] Y;
    static double A;
    static double B;

    static void Main()
    {
        Random rand = new Random();

        int N_x = 18;
        int N_y = 40;
        double D_x = 25;
        double D_y = 20;

        X = new double[N_x];
        Y = new double[N_y];

        for (int i = 0; i < N_x; i++)
            X[i] = rand.NextDouble() * D_x; 

        for (int i = 0; i < N_y; i++)
            Y[i] = rand.NextDouble() * D_y; 

        Thread T0 = new Thread(CalcA);
        Thread T1 = new Thread(CalcB);

        T0.Name = "T0";
        T1.Name = "T1";

        T0.Priority = ThreadPriority.AboveNormal;
        T1.Priority = ThreadPriority.Highest;

        T0.Start();
        T1.Start();

        T0.Join();
        T1.Join();

        Console.ReadKey();
    }

    static void CalcA()
    {
        double prod = 1;
        foreach (var xi in X)
            prod *= (xi + 1);
        A = 5 + prod;
        Console.WriteLine($"[{Thread.CurrentThread.Name}] A пораховано");
        Console.WriteLine($"Результат A: {A}");
    }

    static void CalcB()
    {
        double sum = 0;
        foreach (var yi in Y)
        {
            double val = yi * Math.Sin(Math.E * yi * yi);
            if (val < 0) val = 0;
            sum += Math.Pow(Math.PI, 3) * Math.Sqrt(val);
        }
        B = sum;
        Console.WriteLine($"[{Thread.CurrentThread.Name}] B пораховано");
        Console.WriteLine($"Результат B: {B}");
    }
}