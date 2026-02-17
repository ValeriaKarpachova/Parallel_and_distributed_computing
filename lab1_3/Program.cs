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

        // Параметры
        int N_x = 18;
        int N_y = 40;
        double D_x = 25;
        double D_y = 20;

        // Инициализация массивов случайными числами
        X = new double[N_x];
        Y = new double[N_y];

        for (int i = 0; i < N_x; i++)
            X[i] = rand.NextDouble() * D_x; // [0, DX]

        for (int i = 0; i < N_y; i++)
            Y[i] = rand.NextDouble() * D_y; // [0, DY]

        // Создание потоков
        Thread T0 = new Thread(CalcA);
        Thread T1 = new Thread(CalcB);

        // Задаем имена
        T0.Name = "T0";
        T1.Name = "T1";

        // Устанавливаем приоритет
        T0.Priority = ThreadPriority.AboveNormal;
        T1.Priority = ThreadPriority.Highest;

        // Запуск потоков
        T0.Start();
        T1.Start();

        // Ожидание завершения потоков
        T0.Join();
        T1.Join();

        // Вывод результатов
        Console.WriteLine($"\nРезультат A: {A}");
        Console.WriteLine($"Результат B: {B}");

        Console.ReadKey();
    }

    // T0: вычисление A
    static void CalcA()
    {
        double prod = 1;
        foreach (var xi in X)
            prod *= (xi + 1);
        A = 5 + prod;
        Console.WriteLine($"[{Thread.CurrentThread.Name}] A пораховано");
    }

    // T1: вычисление B
    static void CalcB()
    {
        double sum = 0;
        foreach (var yi in Y)
        {
            // Чтобы избежать ошибок при отрицательном sqrt
            double val = yi * Math.Sin(Math.E * yi * yi);
            if (val < 0) val = 0;
            sum += Math.Pow(Math.PI, 3) * Math.Sqrt(val);
        }
        B = sum;
        Console.WriteLine($"[{Thread.CurrentThread.Name}] B пораховано");
    }
}
