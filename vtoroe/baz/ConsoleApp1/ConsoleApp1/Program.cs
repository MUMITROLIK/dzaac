using System;

static class StringExtensions
{
    public static string NormalizeSpaces(this string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "—";

        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', parts);
    }
}

class Program
{
    static void Main()
    {
        string? text1 = "   Hello     world   from   C#   ";
        string? text2 = "      ";
        string? text3 = "LINQ    is     awesome";

        Console.WriteLine($"1️⃣  {text1.NormalizeSpaces()}");
        Console.WriteLine($"2️⃣  {text2.NormalizeSpaces()}");
        Console.WriteLine($"3️⃣  {text3.NormalizeSpaces()}");
    }
}
