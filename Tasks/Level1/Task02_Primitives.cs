using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Показывает значения и типы базовых переменных.</summary>
public sealed class Task02_Primitives : ITask
{
    /// <inheritdoc />
    public string Title => "Переменные примитивных типов";
    /// <inheritdoc />
    public string Description => "Объявить переменные разных типов и вывести их значения вместе с именами типов.";
    /// <inheritdoc />
    public string[] Requirements => ["Использовать int, long, double, float, decimal, bool, char и string.", "Показать GetType().Name.", "Для float и decimal указать суффиксы f и m."];
    /// <inheritdoc />
    public void Run()
    {
        int integer = 42; long large = 9_000_000_000L; double precise = 3.14159;
        float single = 2.5f; decimal money = 19.99m; bool enabled = true; char letter = 'C'; string text = "C#";
        Show(nameof(integer), integer); Show(nameof(large), large); Show(nameof(precise), precise);
        Show(nameof(single), single); Show(nameof(money), money); Show(nameof(enabled), enabled);
        Show(nameof(letter), letter); Show(nameof(text), text);
    }
    private static void Show<T>(string name, T value) => Console.WriteLine($"{name} = {value} ({value?.GetType().Name ?? typeof(T).Name})");
}
