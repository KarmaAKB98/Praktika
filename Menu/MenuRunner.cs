using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;

namespace CSharpPracticum.Menu;

/// <summary>Управляет главным меню и меню уровней практикума.</summary>
public sealed class MenuRunner
{
    private readonly IReadOnlyList<ITask> _level1 =
    [new Task01_HelloWorld(), new Task02_Primitives(), new Task03_Calculator(),
     new Task04_EvenNumber(), new Task05_MultiplicationTable(), new Task06_DigitSum(),
     new Task07_ReverseString(), new Task08_FizzBuzz(), new Task09_ArrayStatistics(),
     new Task10_Sorting(), new Task11_MatrixDiagonal(), new Task12_Palindrome(),
     new Task13_WordCounter(), new Task14_AgeCalculator(), new Task15_GitBasics()];

    /// <summary>Запускает главное меню до выбора выхода.</summary>
    public void Run()
    {
        while (true)
        {
            if (!Console.IsOutputRedirected) Console.Clear();
            Console.WriteLine("=== Практикум по C# ===\n1. Уровень 1 — Базовый (задания 1–15)\n2. Уровень 2 — Средний (задания 16–35) — пока не добавлен\n3. Уровень 3 — Продвинутый (задания 36–50) — пока не добавлен\n4. Выход");
            Console.Write("\nВыберите уровень: ");
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            if (choice is "4" or "0" or "q" or "Q") return;
            if (choice == "1") RunLevel1();
            else if (choice is "2" or "3") { Console.WriteLine("Задания этого уровня пока не реализованы."); Pause(); }
            else { Console.WriteLine("Неизвестный пункт меню."); Pause(); }
        }
    }

    private void RunLevel1()
    {
        while (true)
        {
            if (!Console.IsOutputRedirected) Console.Clear();
            Console.WriteLine("--- Уровень 1: Базовый ---");
            for (int index = 0; index < _level1.Count; index++) Console.WriteLine($"{index + 1}. {_level1[index].Title}");
            Console.WriteLine("0. Назад");
            Console.Write("\nВыберите задание: ");
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            if (choice is "0" or "q" or "Q") return;
            if (!int.TryParse(choice, out int number) || number < 1 || number > _level1.Count)
            { Console.WriteLine("Введите номер задания от 1 до 15 или 0 для возврата."); Pause(); continue; }

            ITask selected = _level1[number - 1];
            Console.Clear();
            PrintTaskInfo(number, selected);
            try { selected.Run(); }
            catch (Exception exception) { Console.WriteLine($"\nПри выполнении произошла ошибка: {exception.Message}"); }
            Pause();
        }
    }

    private static void PrintTaskInfo(int number, ITask task)
    {
        Console.WriteLine(new string('=', 58));
        Console.WriteLine($"Задание {number}. {task.Title}\n{new string('-', 58)}\nОписание:\n  {task.Description}\n\nТребования:");
        foreach (string requirement in task.Requirements) Console.WriteLine($"  - {requirement}");
        Console.WriteLine(new string('-', 58));
    }

    private static void Pause()
    {
        Console.WriteLine("\nНажмите Enter для возврата в меню...");
        Console.ReadLine();
    }
}
