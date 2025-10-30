using System;
using System.Collections.Generic;
using System.Linq;

record Student(int Id, string Name, string Group, int Avg, bool IsActive, string Email);

class Program
{
    static void Main()
    {
        var students = new List<Student>
        {
            new(1, "Oleh", "IT-21", 91, true, "oleh@mail.com"),
            new(2, "Anna", "IT-21", 78, true, "anna@mail.com"),
            new(3, "Kateryna", "CS-22", 84, false, "katya@mail.com"),
            new(4, "Maksym", "IT-21", 95, true, "max@mail.com"),
            new(5, "Sofiia", "CS-22", 88, true, "sofiia@mail.com"),
            new(6, "Vlad", "CS-23", 70, false, "vlad@mail.com"),
            new(7, "Dmytro", "CS-22", 83, true, "dmytro@mail.com"),
            new(8, "Iryna", "CS-23", 92, true, "iryna@mail.com")
        };

        var groups =
            from s in students
            group s by s.Group into g
            let avgScore = g.Average(s => s.Avg)
            let activeCount = g.Count(s => s.IsActive)
            orderby avgScore descending
            select new
            {
                Group = g.Key,
                Total = g.Count(),
                Active = activeCount,
                Avg = Math.Round(avgScore, 2)
            };

        Console.WriteLine("Аналіз по групах:\n");
        foreach (var g in groups)
            Console.WriteLine($"{g.Group,-6} | Усього: {g.Total,2} | Активних: {g.Active,2} | Середній бал: {g.Avg}");
    }
}
