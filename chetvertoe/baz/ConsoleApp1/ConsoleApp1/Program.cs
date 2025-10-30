using System;
using System.Linq.Expressions;

class Program
{
    static void Main()
    {
        // Звичайна лямбда — виконується відразу
        Func<int, bool> isEven = x => x % 2 == 0;

        // Виразне дерево — це "опис коду", не виконується одразу
        Expression<Func<int, bool>> expr = x => x % 2 == 0;

        Console.WriteLine("Результат лямбди:");
        Console.WriteLine($"4 парне? {isEven(4)}");
        Console.WriteLine($"7 парне? {isEven(7)}\n");

        Console.WriteLine("Виразне дерево:");
        Console.WriteLine(expr); // просто текст формули
    }
}
