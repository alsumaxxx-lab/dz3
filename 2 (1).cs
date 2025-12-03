using System;

namespace дз2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите первое число: ");
            int a = check();

            Console.Write("Введите второе число: ");
            int b = check();

            Console.Write("Введите третье число: ");
            int c = check();
            int max = Max3(a, b, c);
            Console.WriteLine($"Максимальное число: {max}");
        }
        static int Max3(int a, int b, int c)
        {
            if (a >= b && a >= c)
            {
                return a;
            }
            else if (b >= a && b >= c)
            {
                return b;
            }
            else
            {
                return c;
            }
        }
        static int check()
        {
            int number;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out number))
                {
                    return number;
                }
                else
                {
                    Console.Write("Некорректный ввод. Пожалуйста, введите целое число: ");
                }
            }
        }

    }
}
