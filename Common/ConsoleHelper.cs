using System.Globalization;

namespace CSharpPracticum.Common;

public static class ConsoleHelper
{
    public static int ReadInt(string prompt, int? min = null, int? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) &&
                (min is null || value >= min) && (max is null || value <= max)) return value;
            Console.WriteLine("Введите корректное целое число" +
                (min is null && max is null ? "." : $" в диапазоне {min?.ToString() ?? "−∞"}…{max?.ToString() ?? "+∞"}."));
        }
    }

    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && double.IsFinite(value)) return value;
            Console.WriteLine("Введите корректное конечное число.");
        }
    }
}
