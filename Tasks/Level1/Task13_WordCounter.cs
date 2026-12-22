using CSharpPracticum.Common;
using System.Text.RegularExpressions;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Подсчитывает частоту слов в тексте с помощью Dictionary.</summary>
public sealed class Task13_WordCounter : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Счётчик вхождений слов";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Разбить текст на слова и вывести частоты по убыванию.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Использовать Dictionary<string, int>.", "Игнорировать регистр и разделять по пунктуации.", "Сортировать результат по убыванию количества."];
    /// <summary>Запускает решение задания.</summary>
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
