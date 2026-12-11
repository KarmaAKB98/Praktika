using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Проверяет чётность двумя способами.</summary>
public sealed class Task04_EvenNumber : ITask
{
    /// <inheritdoc />
    public string Title => "Чётность числа (два способа)";
    /// <inheritdoc />
    public string Description => "Определить чётность введённого целого числа двумя отдельными методами.";
    /// <inheritdoc />
    public string[] Requirements => ["Первый метод использует остаток от деления на 2.", "Второй метод использует тернарный оператор.", "Показать результаты обоих методов."];
    /// <inheritdoc />
    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");
        Console.WriteLine($"Через % 2: {(IsEvenByRemainder(number) ? "чётное" : "нечётное")}");
        Console.WriteLine($"Тернарным оператором: {IsEvenByTernary(number)}");
    }
    private static bool IsEvenByRemainder(int number) => number % 2 == 0;
    private static string IsEvenByTernary(int number) => number % 2 == 0 ? "чётное" : "нечётное";
}
