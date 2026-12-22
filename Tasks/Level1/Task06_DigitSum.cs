using CSharpPracticum.Common;
using System.Globalization;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Считает сумму цифр строковым и арифметическим способами.</summary>
public sealed class Task06_DigitSum : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Сумма цифр числа";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Вычислить сумму цифр введённого целого числа двумя способами.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Первый способ проходит по строковому представлению.", "Второй использует деление и остаток в цикле while.", "Отрицательное число обрабатывается по модулю."];
    /// <summary>Запускает решение задания.</summary>
    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");
        Console.WriteLine($"По строке: {SumByString(number)}");
        Console.WriteLine($"Арифметически: {SumByArithmetic(number)}");
    }
    private static int SumByString(int number)
    {
        string digits = Math.Abs((long)number).ToString(CultureInfo.InvariantCulture); int sum = 0;
        foreach (char digit in digits) sum += int.Parse(digit.ToString(), CultureInfo.InvariantCulture);
        return sum;
    }
    private static long SumByArithmetic(int number)
    {
        long remaining = Math.Abs((long)number); long sum = 0;
        while (remaining > 0) { sum += remaining % 10; remaining /= 10; }
        return sum;
    }
}
