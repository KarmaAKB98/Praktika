using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Печатает таблицу умножения от 1 до 10.</summary>
public sealed class Task05_MultiplicationTable : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Таблица умножения 10×10";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Вывести все произведения чисел от 1 до 10 в виде ровной таблицы.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Использовать вложенные циклы for.", "Выровнять столбцы."];
    /// <summary>Запускает решение задания.</summary>
    public void Run()
    {
        Console.Write("    "); for (int column = 1; column <= 10; column++) Console.Write($"{column,4}"); Console.WriteLine();
        for (int row = 1; row <= 10; row++)
        {
            Console.Write($"{row,3} ");
            for (int column = 1; column <= 10; column++) Console.Write($"{row * column,4}");
            Console.WriteLine();
        }
    }
}
