using CSharpPracticum.Common;
using System.Diagnostics;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Сравнивает пузырьковую сортировку и сортировку вставками.</summary>
public sealed class Task10_Sorting : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Сортировка пузырьком + вставками";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Отсортировать одинаковые наборы из 10 000 чисел двумя алгоритмами и замерить время.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Реализовать отдельные BubbleSort и InsertionSort.", "Не использовать LINQ и Array.Sort.", "Измерить время через Stopwatch."];
    /// <summary>Запускает решение задания.</summary>
    public void Run()
    {
        Random random = new(); int[] source = new int[10_000];
        for (int index = 0; index < source.Length; index++) source[index] = random.Next(-100_000, 100_001);
        int[] bubble = (int[])source.Clone(); int[] insertion = (int[])source.Clone();
        Stopwatch watch = Stopwatch.StartNew(); BubbleSort(bubble); watch.Stop(); long bubbleMs = watch.ElapsedMilliseconds;
        watch.Restart(); InsertionSort(insertion); watch.Stop();
        Console.WriteLine($"Пузырьковая сортировка: {bubbleMs} мс");
        Console.WriteLine($"Сортировка вставками: {watch.ElapsedMilliseconds} мс");
        Console.WriteLine($"Результаты совпадают: {AreEqual(bubble, insertion)}; массив отсортирован: {IsSorted(bubble)}");
    }
    private static void BubbleSort(int[] values)
    {
        for (int end = values.Length - 1; end > 0; end--)
        {
            bool changed = false;
            for (int index = 0; index < end; index++) if (values[index] > values[index + 1])
            { (values[index], values[index + 1]) = (values[index + 1], values[index]); changed = true; }
            if (!changed) break;
        }
    }
    private static void InsertionSort(int[] values)
    {
        for (int index = 1; index < values.Length; index++)
        {
            int item = values[index], position = index - 1;
            while (position >= 0 && values[position] > item) { values[position + 1] = values[position]; position--; }
            values[position + 1] = item;
        }
    }
    private static bool AreEqual(int[] left, int[] right) { for (int i = 0; i < left.Length; i++) if (left[i] != right[i]) return false; return true; }
    private static bool IsSorted(int[] values) { for (int i = 1; i < values.Length; i++) if (values[i - 1] > values[i]) return false; return true; }
}
