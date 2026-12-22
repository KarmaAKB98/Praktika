using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Выводит последовательность FizzBuzz от 1 до 100.</summary>
public sealed class Task08_FizzBuzz : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "FizzBuzz 1–100";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Заменять числа, кратные 3 и 5, словами Fizz и Buzz.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Для кратных 15 выводить FizzBuzz.", "Сначала проверять кратность 15, затем 3 и 5."];
    /// <summary>Запускает решение задания.</summary>
    public void Run()
    {
        for (int number = 1; number <= 100; number++)
        {
            if (number % 15 == 0) Console.WriteLine("FizzBuzz");
            else if (number % 3 == 0) Console.WriteLine("Fizz");
            else if (number % 5 == 0) Console.WriteLine("Buzz");
            else Console.WriteLine(number);
        }
    }
}
