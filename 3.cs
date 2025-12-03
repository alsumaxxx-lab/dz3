using System;

namespace дз3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintLine();
            PrintLine(count: 7);
            PrintLine(symbol: "&");
            PrintLine("+", 6);
        }
        static void PrintLine(string symbol = "*", int count = 10)
        {
            for (int i = 0; i < count; i++)
            {
                Console.Write(symbol);
            }
            Console.WriteLine();
        }
    }
}
