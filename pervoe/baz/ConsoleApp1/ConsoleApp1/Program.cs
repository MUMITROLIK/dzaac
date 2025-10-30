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

        var result = students
            .Where(s => s.IsActive && s.Avg >= 80)
            .OrderByDescending(s => s.Avg)
            .ThenBy(s => s.Name)
            .Select(s => new { s.Name, s.Avg });

        Console.WriteLine("Активні студенти з середнім >= 80:\n");
        foreach (var s in result)
            Console.WriteLine($"{s.Name,-10}  {s.Avg}");
    }
}
