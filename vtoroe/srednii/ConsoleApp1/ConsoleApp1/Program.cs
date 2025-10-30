using System;

static class StringExtensions
{
    public static string Clean(this string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "—";

        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', parts);
    }

    public static string TrimTo(this string input, int maxLen)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return input.Length > maxLen ? input.Substring(0, maxLen) : input;
    }

    public static string AddEllipsis(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return input.EndsWith("...") ? input : input + "...";
    }
}

class Program
{
    static void Main()
    {
        string text1 = "   This    is   a   very   long   line    with   extra spaces   ";
        string text2 = "Short text";

        var result1 = text1.Clean().TrimTo(25).AddEllipsis();
        var result2 = text2.Clean().TrimTo(25).AddEllipsis();

        Console.WriteLine($"1️⃣ {result1}");
        Console.WriteLine($"2️⃣ {result2}");
    }
}
