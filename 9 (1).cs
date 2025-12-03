using System;

namespace дз9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длины сторон треугольника");

            Console.Write("a: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("b: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("c: ");
            int c = int.Parse(Console.ReadLine());

            bool canFormTriangle = IsTriangle(in a, in b, in c);

            if (canFormTriangle)
            {
                Console.WriteLine("Отрезки могут образовать треугольник.");
            }
            else
            {
                Console.WriteLine("Отрезки не могут образовать треугольник.");
            }
        }

        static bool IsTriangle(in int a, in int b, in int c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
            {
                return false;
            }
            return (a + b > c) && (a + c > b) && (b + c > a);
        }
    }
}
