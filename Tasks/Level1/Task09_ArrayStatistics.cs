using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Вычисляет базовую статистику массива без LINQ.</summary>
public sealed class Task09_ArrayStatistics : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Массивы: min/max/sum/avg";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Создать массив случайных чисел и найти минимум, максимум, сумму и среднее.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Не использовать LINQ.", "Оформить вычисления четырьмя отдельными методами.", "Для пустого массива вернуть 0."];
    /// <summary>Запускает решение задания.</summary>
    public void Run()
    {
        int[] numbers = new int[20]; Random random = new();
        for (int index = 0; index < numbers.Length; index++) numbers[index] = random.Next(1, 101);
        Console.WriteLine($"Массив: {string.Join(", ", numbers)}");
        Console.WriteLine($"Минимум: {FindMin(numbers)}"); Console.WriteLine($"Максимум: {FindMax(numbers)}");
        Console.WriteLine($"Сумма: {CalculateSum(numbers)}"); Console.WriteLine($"Среднее: {CalculateAverage(numbers):F2}");
    }
    private static int FindMin(int[] values) { if (values.Length == 0) return 0; int result = values[0]; foreach (int value in values) if (value < result) result = value; return result; }
    private static int FindMax(int[] values) { if (values.Length == 0) return 0; int result = values[0]; foreach (int value in values) if (value > result) result = value; return result; }
    private static long CalculateSum(int[] values) { long sum = 0; foreach (int value in values) sum += value; return sum; }
    private static double CalculateAverage(int[] values) => values.Length == 0 ? 0 : (double)CalculateSum(values) / values.Length;
}
