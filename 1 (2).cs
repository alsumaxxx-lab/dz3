using System;

namespace дз1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите целое число ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                int module = Abs(number);
                Console.WriteLine($"Модуль числа равен {module}");
            }
            else
            {
                Console.WriteLine("Ошибка ввода.");
            }
        }
        static int Abs(int x)
        {
            if (x < 0)
            {
                return -x;
            }
            else
            {
                return x;
            }
        }

    }
}
