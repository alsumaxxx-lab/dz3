using System;

namespace дз8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите число: ");
            int n = int.Parse(Console.ReadLine());

            int sum = SumDigitsRec(n);
            Console.WriteLine("Сумма цифр: " + sum);
        }
        static int SumDigitsRec(int n)
        {
            if (n == 0) return 0;

            int digit = n % 10;
            if (digit < 0) digit = -digit;

            return digit + SumDigitsRec(n / 10);
        }
    }
}
