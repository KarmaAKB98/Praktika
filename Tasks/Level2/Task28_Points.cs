using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Проверяет равенство точек и уникальность HashSet.</summary>
public sealed class Task28_Points : ITask
{
    private sealed class Point(int x, int y) : IEquatable<Point>
    {
        public int X { get; } = x;
        public int Y { get; } = y;
        public bool Equals(Point? other) => other is not null && X == other.X && Y == other.Y;
        public override bool Equals(object? obj) => obj is Point other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public override string ToString() => $"({X}, {Y})";
    }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Equals и GetHashCode для Point";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Считать точки с одинаковыми координатами равными и хранить уникальные точки.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Переопределить Equals и GetHashCode.", "Реализовать IEquatable<Point>.", "Проверить HashSet<Point>."];
    /// <summary>Показывает сравнение точек и число уникальных точек.</summary>
    public void Run()
    {
        Point first = new(2, 5), duplicate = new(2, 5); HashSet<Point> points = [first, duplicate, new(5, 2)];
        Console.WriteLine($"Точки равны: {first.Equals(duplicate)}; уникальных: {points.Count}; {string.Join(", ", points)}");
    }
}
