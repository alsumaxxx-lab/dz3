using System;

namespace дз5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите строку");
            string inputString = Console.ReadLine();
            Console.WriteLine("Введите символ для поиска");
            char inputChar = Console.ReadKey().KeyChar;
            Console.WriteLine();
            if (TryIndexOf(inputString, inputChar, out int index))
            {
                Console.WriteLine($"Символ '{inputChar}' найден на индексе: {index}");
            }
            else
            {
                Console.WriteLine($"Символ '{inputChar}' не найден в строке.");
            }
        }
        static bool TryIndexOf(string s, char ch, out int index)
        {
            index = s.IndexOf(ch);
            return index != -1;
        }
    }
}
