using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Показывает названия и типы дней недели.</summary>
public sealed class Task21_Weekdays : ITask
{
    /// <summary>Дни недели, начиная с понедельника.</summary>
    public enum DayOfWeek { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "enum: дни недели";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Для каждого дня вывести русское название и признак выходного.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Описать семь дней через enum.", "Реализовать IsWeekend и GetRussianName."];
    /// <summary>Демонстрирует все дни недели.</summary>
    public void Run()
    {
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>()) Console.WriteLine($"{GetRussianName(day)} — выходной: {IsWeekend(day)}");
    }
    private static bool IsWeekend(DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday;
    private static string GetRussianName(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => "Понедельник", DayOfWeek.Tuesday => "Вторник", DayOfWeek.Wednesday => "Среда",
        DayOfWeek.Thursday => "Четверг", DayOfWeek.Friday => "Пятница", DayOfWeek.Saturday => "Суббота", DayOfWeek.Sunday => "Воскресенье",
        _ => throw new ArgumentOutOfRangeException(nameof(day))
    };
}
