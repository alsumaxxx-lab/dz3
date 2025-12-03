using System;

namespace дз7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine();

            string reversed = ReverseRec(input, input.Length - 1);
            Console.WriteLine("Перевернутая строка: " + reversed);
        }

        static string ReverseRec(string s, int index)
        {
            if (index < 0)
            {
                return "";
            }
            return s[index] + ReverseRec(s, index - 1);
        }
    }
}
