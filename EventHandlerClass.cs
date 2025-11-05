using System;

namespace PracticalWork
{
    public class EventHandlerClass
    {
        public void OnDivisionOccurred(object? sender, DivisionEventArgs e)
        {
            Console.WriteLine("=== Обробка події цілочисельного ділення ===");
            Console.WriteLine($"Об’єкт-ініціатор: {sender?.GetType().Name}");
            Console.WriteLine($"Операція: {e.Dividend} / {e.Divisor} = {e.Result}");
            Console.WriteLine();
        }
    }
}
