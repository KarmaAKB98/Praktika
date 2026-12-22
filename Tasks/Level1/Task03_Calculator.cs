using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Выполняет простые арифметические операции.</summary>
public sealed class Task03_Calculator : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Калькулятор с обработкой деления на ноль";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Принимает два числа и оператор (+, -, *, /), затем выводит результат.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Обрабатывать оператор через switch.", "Не падать при делении на ноль.", "Сообщать о неизвестной операции.", "Проверять ввод чисел."];
    /// <summary>Запускает решение задания.</summary>
    public void Run()
    {
        double left = ConsoleHelper.ReadDouble("Первое число: ");
        Console.Write("Операция (+, -, *, /): "); string op = (Console.ReadLine() ?? string.Empty).Trim();
        double right = ConsoleHelper.ReadDouble("Второе число: ");
        switch (op)
        {
            case "+": Console.WriteLine($"Результат: {left + right}"); break;
            case "-": Console.WriteLine($"Результат: {left - right}"); break;
            case "*": Console.WriteLine($"Результат: {left * right}"); break;
            case "/" when right == 0: Console.WriteLine("Ошибка: деление на ноль."); break;
            case "/": Console.WriteLine($"Результат: {left / right}"); break;
            default: Console.WriteLine("Неизвестная операция"); break;
        }
    }
}
