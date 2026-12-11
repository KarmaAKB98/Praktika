using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Выводит приветствие и текущую дату.</summary>
public sealed class Task01_HelloWorld : ITask
{
    /// <inheritdoc />
    public string Title => "Hello, World + текущая дата";
    /// <inheritdoc />
    public string Description => "Вывести приветствие и текущую дату в формате dd.MM.yyyy.";
    /// <inheritdoc />
    public string[] Requirements => ["Использовать Console.WriteLine.", "Получить дату через DateTime.Now.", "Вывести приветствие и дату отдельными строками."];
    /// <inheritdoc />
    public void Run() { Console.WriteLine("Hello, World!"); Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy")); }
}
