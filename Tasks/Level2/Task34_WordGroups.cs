using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Группирует слова по первой букве.</summary>
public sealed class Task34_WordGroups : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "LINQ: группировка слов по первой букве";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Сгруппировать слова по первой букве и упорядочить группы и слова.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Использовать GroupBy.", "Сортировать группы и слова внутри каждой группы."];
    /// <summary>Выводит сгруппированные слова.</summary>
    public void Run()
    {
        string[] words = ["арбуз", "ананас", "берёза", "банан", "вишня", "вафля", "груша", "гриб", "дом", "дуб", "ель", "ежевика"];
        foreach (var group in words.GroupBy(word => char.ToUpperInvariant(word[0])).OrderBy(group => group.Key))
            Console.WriteLine($"{group.Key}: {string.Join(", ", group.OrderBy(word => word, StringComparer.CurrentCulture))}");
    }
}
