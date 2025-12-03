using System;

namespace дз4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Repeat("Hi", 3));
        }
        static string Repeat(string text, int times = 3)
        {
            string result = "";
            for (int i = 0; i < times; i++)
            {
                result += text;
            }
            return result;
        }
    }
}
