using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Создаёт чётные числа лениво через yield return.</summary>
public sealed class Task39_EvenGenerator : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "yield return — чётные числа";
    /// <summary>Описание задания.</summary>
    public string Description => "Вернуть чётные числа без промежуточного списка.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Использовать yield return.", "Показать ленивость в foreach."];
    /// <summary>Демонстрирует генератор.</summary>
    public void Run() { foreach (int value in GetEvenNumbers(10)) Console.WriteLine($"Получено: {value}"); }
    private static IEnumerable<int> GetEvenNumbers(int max) { for(int number=0;number<=max;number+=2) { Console.WriteLine($"Генератор готовит {number}"); yield return number; } }
}
