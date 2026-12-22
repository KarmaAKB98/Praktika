using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Находит повторы двумя способами.</summary>
public sealed class Task36_Duplicates : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Дубликаты: HashSet и GroupBy";
    /// <summary>Описание задания.</summary>
    public string Description => "Найти повторяющиеся числа двумя способами.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Использовать HashSet и LINQ GroupBy.", "Сравнить результаты."];
    /// <summary>Показывает результаты обоих методов.</summary>
    public void Run() { List<int> values = [2,5,2,7,5,5,8,9,7]; int[] a = FindWithHashSet(values), b = FindWithGroups(values); Console.WriteLine($"HashSet: {string.Join(", ", a)}; GroupBy: {string.Join(", ", b)}; равны: {a.SequenceEqual(b)}"); }
    private static int[] FindWithHashSet(IEnumerable<int> values) { HashSet<int> seen = [], duplicates = []; foreach (int value in values) if (!seen.Add(value)) duplicates.Add(value); return duplicates.Order().ToArray(); }
    private static int[] FindWithGroups(IEnumerable<int> values) => values.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).Order().ToArray();
}
