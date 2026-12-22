using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Выполняет LINQ-запросы по сотрудникам.</summary>
public sealed class Task33_EmployeesLinq : ITask
{
    private sealed record Employee(string Name, int Age, decimal Salary, string Department);
    /// <summary>Возвращает название задания.</summary>
    public string Title => "LINQ: сотрудники";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Вывести топ зарплат, средние по отделам и сотрудников старше 30.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Использовать Top 3, GroupBy/Average и Where.", "В списке не меньше 10 сотрудников."];
    /// <summary>Показывает три выборки сотрудников.</summary>
    public void Run()
    {
        List<Employee> employees =
        [
            new("Анна", 29, 120000, "Разработка"), new("Борис", 41, 150000, "Продажи"), new("Вера", 35, 132000, "Разработка"),
            new("Глеб", 27, 95000, "Поддержка"), new("Дина", 32, 110000, "Продажи"), new("Егор", 45, 170000, "Разработка"),
            new("Жанна", 31, 105000, "Поддержка"), new("Илья", 26, 90000, "Продажи"), new("Кира", 38, 140000, "Разработка"),
            new("Лев", 33, 115000, "Поддержка")
        ];
        Console.WriteLine("Топ-3: " + string.Join("; ", employees.OrderByDescending(e => e.Salary).Take(3).Select(e => $"{e.Name} {e.Salary}")));
        foreach (var group in employees.GroupBy(e => e.Department)) Console.WriteLine($"{group.Key}: средняя зарплата {group.Average(e => e.Salary):F0}");
        Console.WriteLine("Старше 30: " + string.Join(", ", employees.Where(e => e.Age > 30).Select(e => e.Name)));
    }
}
