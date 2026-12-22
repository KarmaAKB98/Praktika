using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;
using CSharpPracticum.Tasks.Level2;
using CSharpPracticum.Tasks.Level3;

namespace CSharpPracticum.Menu;

public sealed class MenuRunner
{
    private readonly IReadOnlyList<(int Number, ITask Task)> _level1 =
    [(1, new Task01_HelloWorld()), (2, new Task02_Primitives()), (3, new Task03_Calculator()),
     (4, new Task04_EvenNumber()), (5, new Task05_MultiplicationTable()), (6, new Task06_DigitSum()),
     (7, new Task07_ReverseString()), (8, new Task08_FizzBuzz()), (9, new Task09_ArrayStatistics()),
     (10, new Task10_Sorting()), (11, new Task11_MatrixDiagonal()), (12, new Task12_Palindrome()),
     (13, new Task13_WordCounter()), (14, new Task14_AgeCalculator())];

    private readonly IReadOnlyList<(int Number, ITask Task)> _level2 =
    [(16, new Task16_StringExtensions()), (17, new Task17_StringBuilderBenchmark()), (18, new Task18_ParseComparison()),
     (19, new Task19_CustomCollections()), (20, new Task20_GenericMethods()), (21, new Task21_Weekdays()),
     (23, new Task23_Nullable()), (24, new Task24_Animals()), (25, new Task25_Shapes()),
     (26, new Task26_DiscountStrategy()), (27, new Task27_Students()), (28, new Task28_Points()),
     (29, new Task29_Notifications()), (30, new Task30_BankAccount()), (31, new Task31_DisposableFileWriter()),
     (32, new Task32_Temperature()), (33, new Task33_EmployeesLinq()), (34, new Task34_WordGroups()), (35, new Task35_GitWorkflow())];

    private readonly IReadOnlyList<(int Number, ITask Task)> _level3 =
    [(36, new Task36_Duplicates()), (37, new Task37_FibonacciMemo()), (38, new Task38_ListLinkedList()),
     (39, new Task39_EvenGenerator()), (40, new Task40_AsyncDownload()), (41, new Task41_WhenAll()),
     (42, new Task42_Cancellation()), (43, new Task43_ExceptionOrder()), (44, new Task44_TodoJson()),
     (45, new Task45_LibraryDemo()), (46, new Task46_GitStash()), (47, new Task47_GitSquash()),
     (48, new Task48_GitTag()), (49, new Task49_GitReflog()), (50, new Task50_GitBisect())];

    public void Run()
    {
        while (true)
        {
            if (!Console.IsOutputRedirected) Console.Clear();
            Console.WriteLine("=== Практикум по C# ===\n1. Уровень 1 — Базовый (задания 1–14)\n2. Уровень 2 — Средний (задания 16–35)\n3. Уровень 3 — Продвинутый (задания 36–50)\n4. Выход");
            Console.Write("\nВыберите уровень: ");
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            if (choice is "4" or "0" or "q" or "Q") return;
            if (choice == "1") RunTaskMenu("Уровень 1: Базовый", _level1);
            else if (choice == "2") RunTaskMenu("Уровень 2: Средний", _level2);
            else if (choice == "3") RunTaskMenu("Уровень 3: Продвинутый", _level3);
            else { Console.WriteLine("Неизвестный пункт меню."); Pause(); }
        }
    }

    private static void RunTaskMenu(string title, IReadOnlyList<(int Number, ITask Task)> tasks)
    {
        while (true)
        {
            if (!Console.IsOutputRedirected) Console.Clear();
            Console.WriteLine($"--- {title} ---");
            for (int index = 0; index < tasks.Count; index++) Console.WriteLine($"{tasks[index].Number}. {tasks[index].Task.Title}");
            Console.WriteLine("0. Назад");
            Console.Write("\nВыберите задание: ");
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            if (choice is "0" or "q" or "Q") return;
            int selectedIndex = -1;
            if (int.TryParse(choice, out int number)) selectedIndex = tasks.ToList().FindIndex(item => item.Number == number);
            if (selectedIndex < 0)
            { Console.WriteLine("Введите номер задания из списка или 0 для возврата."); Pause(); continue; }

            (int taskNumber, ITask selected) = tasks[selectedIndex];
            Console.Clear();
            PrintTaskInfo(taskNumber, selected);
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
