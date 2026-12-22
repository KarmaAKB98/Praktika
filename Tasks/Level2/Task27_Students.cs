using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Сортирует студентов по оценке и имени.</summary>
public sealed class Task27_Students : ITask
{
    private sealed class Student(string name, double averageGrade) : IComparable<Student>
    {
        public string Name { get; } = name;
        public double AverageGrade { get; } = averageGrade;
        public int CompareTo(Student? other) => other is null ? 1 : other.AverageGrade.CompareTo(AverageGrade);
        public override string ToString() => $"{Name}: {AverageGrade:F1}";
    }
    private sealed class ByNameComparer : IComparer<Student> { public int Compare(Student? x, Student? y) => StringComparer.CurrentCulture.Compare(x?.Name, y?.Name); }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "IComparable и IComparer для Student";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Отсортировать студентов по среднему баллу и отдельно по имени.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Естественная сортировка по убыванию оценки.", "ByNameComparer сортирует по имени."];
    /// <summary>Показывает оба порядка сортировки.</summary>
    public void Run()
    {
        List<Student> students = [new("Ирина", 4.7), new("Борис", 3.9), new("Анна", 4.9), new("Денис", 4.2)];
        students.Sort(); Console.WriteLine("По оценке: " + string.Join("; ", students));
        students.Sort(new ByNameComparer()); Console.WriteLine("По имени: " + string.Join("; ", students));
    }
}
