using System;
using System.Collections.Generic;
using System.Linq;

record Product(int Id, string Name, string Category, double Price, bool InStock);

class Program
{
    static void Main()
    {
        var products = new List<Product>
        {
            new(1, "Vape Blueberry", "Vapes", 17.5, true),
            new(2, "Vape Mango", "Vapes", 20.0, false),
            new(3, "Juice Strawberry", "Liquids", 9.9, true),
            new(4, "Pod System", "Devices", 35.0, true),
            new(5, "Vape Mint", "Vapes", 18.5, true),
            new(6, "Coil Pack", "Accessories", 6.9, false)
        };

        var available = products
            .Where(p => p.InStock)
            .OrderBy(p => p.Price)
            .Select(p => new { p.Name, p.Category, p.Price });

        Console.WriteLine("Товари в наявності:\n");
        foreach (var p in available)
            Console.WriteLine($"{p.Name,-20} | {p.Category,-12} | {p.Price,5:F2} €");
    }
}
