using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Сравнивает TryParse с обработкой исключения.</summary>
public sealed class Task18_ParseComparison : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "TryParse vs try/catch";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Сравнить безопасное преобразование строки в число двумя способами.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Оформить TryParse и Parse в отдельных методах.", "Проверить корректную строку и abc."];
    /// <summary>Показывает результаты обоих способов.</summary>
    public void Run()
    {
        foreach (string input in new[] { "123", "abc" })
        {
            bool valid = TryRead(input, out int first); bool parsed = TryReadWithCatch(input, out int second);
            Console.WriteLine($"'{input}': TryParse={valid} ({first}), try/catch={parsed} ({second})");
        }
    }
    private static bool TryRead(string text, out int value) => int.TryParse(text, out value);
    private static bool TryReadWithCatch(string text, out int value)
    {
        try { value = int.Parse(text); return true; }
        catch (FormatException) { value = 0; return false; }
    }
}
