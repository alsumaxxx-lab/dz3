
using System;

namespace дз99
{
    internal class Program
    {
        static int stepsFast = 0;
        static int stepsRec = 0;

        static void Main(string[] args)
        {
            Console.Write("Введите основание (a): ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Введите степень (n): ");
            int n = int.Parse(Console.ReadLine());

            int resultFast = PowFast(a, n);
            Console.WriteLine($"Результат (быстрое): {resultFast}");
            Console.WriteLine($"Количество шагов (быстрое): {stepsFast}");

            stepsRec = 0;

            int resultRec = PowRec(a, n);
            Console.WriteLine($"Результат (обычное): {resultRec}");
            Console.WriteLine($"Количество шагов (обычное): {stepsRec}");
        }
        static int PowFast(int a, int n)
        {
            stepsFast++;
            if (n == 0)
                return 1;
            if (n % 2 == 0)
                return PowFast(a * a, n / 2);
            else
                return a * PowFast(a, n - 1);
        }
        static int PowRec(int a, int n)
        {
            stepsRec++;
            if (n == 0)
                return 1;
            return a * PowRec(a, n - 1);
        }
    }
}
