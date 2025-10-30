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
            new(6, "Coil Pack", "Accessories", 6.9, false),
            new(7, "Battery 18650", "Accessories", 10.0, true)
        };

        var stats =
            from p in products
            group p by p.Category into g
            let avg = g.Average(x => x.Price)
            let total = g.Count()
            let available = g.Count(x => x.InStock)
            orderby avg descending
            select new
            {
                Category = g.Key,
                Count = total,
                InStock = available,
                AvgPrice = Math.Round(avg, 2)
            };

        Console.WriteLine("Аналіз товарів по категоріях:\n");
        foreach (var s in stats)
            Console.WriteLine($"{s.Category,-12} | К-сть: {s.Count,2} | В наявності: {s.InStock,2} | Середня ціна: {s.AvgPrice,6:F2} €");
    }
}
