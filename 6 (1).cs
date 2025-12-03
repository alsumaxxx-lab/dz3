using System;
namespace дз6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = 15;
            Console.WriteLine($"Исходное число : {number}");

            Clamp(ref number, 10, 20);
            Console.WriteLine($"После зажатия: {number}");

            Clamp(ref number, 5, 12);
            Console.WriteLine($"После зажатия: {number}");
        }

        static void Clamp(ref int value, int min, int max)
        {
            if (value < min)
            {
                value = min;
            }
            else if (value > max)
            {
                value = max;
            }
        }
    }
}
