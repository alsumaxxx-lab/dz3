using System;

namespace дз10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine();

            string result = CompressRuns(input);
            Console.WriteLine("Сжатая строка: " + result);
        }

        static string CompressRuns(string s)
        {
            if (s.Length == 0) return "";

            char[] result = new char[s.Length];
            int index = 0;

            for (int i = 0; i < s.Length; i++)
            {
                if (i == 0 || s[i] != s[i - 1])
                {
                    result[index] = s[i];
                    index++;
                }
            }
            return new string(result, 0, index);
        }
    }
}
