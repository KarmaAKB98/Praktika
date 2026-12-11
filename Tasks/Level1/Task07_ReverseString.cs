using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Переворачивает строку без LINQ и Array.Reverse.</summary>
public sealed class Task07_ReverseString : ITask
{
    /// <inheritdoc />
    public string Title => "Реверс строки без LINQ";
    /// <inheritdoc />
    public string Description => "Перевернуть введённую строку циклом от последнего символа к первому.";
    /// <inheritdoc />
    public string[] Requirements => ["Не использовать Array.Reverse и LINQ.", "Корректно обработать пустую строку и строку из одного символа."];
    /// <inheritdoc />
    public void Run()
    {
        Console.Write("Введите строку: "); string value = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Результат: {Reverse(value)}");
    }
    private static string Reverse(string value)
    {
        char[] result = new char[value.Length];
        for (int source = value.Length - 1, target = 0; source >= 0; source--, target++) result[target] = value[source];
        return new string(result);
    }
}
