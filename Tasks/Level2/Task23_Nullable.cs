using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Демонстрирует nullable-значения и безопасный доступ.</summary>
public sealed class Task23_Nullable : ITask
{
    private sealed class Profile { public string Name { get; init; } = string.Empty; }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Nullable-типы, ?? и ?.";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Найти nullable-число и обработать отсутствующие значения.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Использовать FindValue, ??, ?., HasValue и Value."];
    /// <summary>Показывает найденное и отсутствующее значения.</summary>
    public void Run()
    {
        foreach (string key in new[] { "answer", "missing" })
        {
            int? found = FindValue(key); Console.WriteLine($"{key}: {found ?? -1}");
            if (found.HasValue) Console.WriteLine($"Значение: {found.Value}");
        }
        Profile? profile = null; Console.WriteLine($"Имя профиля: {profile?.Name ?? "не задано"}");
    }
    private static int? FindValue(string key) => key == "answer" ? 42 : null;
}
