using System;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        const int n = 10_000_000;
        var numbers = Enumerable.Range(1, n).ToArray();
        var sw = new Stopwatch();

        // 1️⃣ Цикл for
        sw.Start();
        long sumFor = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] % 2 == 0)
                sumFor += numbers[i];
        }
        sw.Stop();
        Console.WriteLine($"Сума (for): {sumFor}");
        Console.WriteLine($"Час (for): {sw.ElapsedMilliseconds} мс\n");

        // 2️⃣ LINQ
        sw.Restart();
        long sumLinq = numbers.Where(x => x % 2 == 0).Sum(x => (long)x);
        sw.Stop();
        Console.WriteLine($"Сума (LINQ): {sumLinq}");
        Console.WriteLine($"Час (LINQ): {sw.ElapsedMilliseconds} мс\n");

        // 3️⃣ PLINQ (паралельний)
        sw.Restart();
        long sumPLinq = numbers
            .AsParallel()
            .Where(x => x % 2 == 0)
            .Sum(x => (long)x);
        sw.Stop();
        Console.WriteLine($"Сума (PLINQ): {sumPLinq}");
        Console.WriteLine($"Час (PLINQ): {sw.ElapsedMilliseconds} мс");
    }
}
