using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Выводит приветствие и текущую дату.</summary>
public sealed class Task01_HelloWorld : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Hello, World + текущая дата";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Вывести приветствие и текущую дату в формате dd.MM.yyyy.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Использовать Console.WriteLine.", "Получить дату через DateTime.Now.", "Вывести приветствие и дату отдельными строками."];
    /// <summary>Запускает решение задания.</summary>
    public void Run() { Console.WriteLine("Hello, World!"); Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy")); }
}
