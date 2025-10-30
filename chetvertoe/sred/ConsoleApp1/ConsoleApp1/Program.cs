using System;
using System.Linq.Expressions;

class Program
{
    static void Main()
    {
        // Створюємо параметр x
        ParameterExpression x = Expression.Parameter(typeof(int), "x");

        // Створюємо частини формули: (x + 10) * 2
        Expression add = Expression.Add(x, Expression.Constant(10));
        Expression multiply = Expression.Multiply(add, Expression.Constant(2));

        // Об'єднуємо все в лямбду-вираз
        Expression<Func<int, int>> expr = Expression.Lambda<Func<int, int>>(multiply, x);

        Console.WriteLine("Виразне дерево:");
        Console.WriteLine(expr); // Виведе формулу

        // Компілюємо у виконуваний код
        Func<int, int> func = expr.Compile();

        // Тестуємо
        Console.WriteLine("\nРезультати обчислення:");
        Console.WriteLine($"x=5  -> {func(5)}");
        Console.WriteLine($"x=15 -> {func(15)}");
    }
}
