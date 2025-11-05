using System;

namespace PracticalWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringAnalyzer.Run();

            Console.WriteLine("=== Завдання 2–3: Події в компоненті MathOperations ===");

            MathOperations math = new MathOperations();
            EventHandlerClass handler = new EventHandlerClass();

            math.IntegerDivision += handler.OnDivisionOccurred;

            Console.WriteLine("Результат додавання: " + math.Add(10, 5));
            Console.WriteLine("Результат віднімання: " + math.Subtract(10, 5));
            Console.WriteLine("Результат множення: " + math.Multiply(10, 5));

            Console.WriteLine("Результат ділення: " + math.Divide(20, 4));

            Console.WriteLine("\nПрограма завершила роботу.");
        }
    }
}
