using CSharpPracticum.Common;
using System.Text.RegularExpressions;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Подсчитывает частоту слов в тексте с помощью Dictionary.</summary>
public sealed class Task13_WordCounter : ITask
{
    /// <inheritdoc />
    public string Title => "Счётчик вхождений слов";
    /// <inheritdoc />
    public string Description => "Разбить текст на слова и вывести частоты по убыванию.";
    /// <inheritdoc />
    public string[] Requirements => ["Использовать Dictionary<string, int>.", "Игнорировать регистр и разделять по пунктуации.", "Сортировать результат по убыванию количества."];
    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine("Введите текст (пустая строка завершает ввод):");
        string text = Console.ReadLine() ?? string.Empty;
        Dictionary<string, int> counts = new(StringComparer.OrdinalIgnoreCase);
        foreach (Match match in Regex.Matches(text, @"[\p{L}\p{Nd}]+"))
        {
            string word = match.Value.ToLowerInvariant();
            counts[word] = counts.TryGetValue(word, out int count) ? count + 1 : 1;
        }
        if (counts.Count == 0) { Console.WriteLine("Слова не найдены."); return; }
        foreach (KeyValuePair<string, int> entry in counts.OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key, StringComparer.Ordinal))
            Console.WriteLine($"{entry.Key} → {entry.Value}");
    }
}
