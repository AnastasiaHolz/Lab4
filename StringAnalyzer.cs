using System;

namespace PracticalWork
{
    public delegate int CharCounterDelegate(string text, char symbol);

    public static class StringAnalyzer
    {
        public static void Run()
        {
            Console.WriteLine("=== Завдання 1: Лямбда-вираз та анонімний метод ===");

            string input = "Hello world!";
            char target = 'l';

            // Лямбда-вираз
            CharCounterDelegate lambdaCounter = (text, symbol) =>
            {
                int count = 0;
                foreach (char c in text)
                    if (c == symbol) count++;
                return count;
            };

            int lambdaResult = lambdaCounter(input, target);
            Console.WriteLine($"[Лямбда] Символ '{target}' зустрічається {lambdaResult} раз(и)");

            // Анонімний метод
            CharCounterDelegate anonCounter = delegate (string text, char symbol)
            {
                int count = 0;
                foreach (char c in text)
                    if (c == symbol) count++;
                return count;
            };

            int anonResult = anonCounter(input, target);
            Console.WriteLine($"[Анонімний метод] Символ '{target}' зустрічається {anonResult} раз(и)");
            Console.WriteLine();
        }
    }
}
