using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Считает площади фигур и сортирует их.</summary>
public sealed class Task25_Shapes : ITask
{
    private interface IShape { string Name { get; } double Area(); double Perimeter(); }
    private sealed class Circle(double radius) : IShape { public string Name => $"Круг r={radius}"; public double Area() => Math.PI * radius * radius; public double Perimeter() => 2 * Math.PI * radius; }
    private sealed class Rectangle(double width, double height) : IShape { public string Name => $"Прямоугольник {width}×{height}"; public double Area() => width * height; public double Perimeter() => 2 * (width + height); }
    private sealed class Triangle(double a, double b, double c) : IShape
    {
        public string Name => $"Треугольник {a},{b},{c}";
        public double Area() { double s = (a + b + c) / 2; return Math.Sqrt(s * (s - a) * (s - b) * (s - c)); }
        public double Perimeter() => a + b + c;
    }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "IShape и сортировка фигур";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Вычислить площадь и периметр пяти фигур, затем отсортировать по площади.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Фигуры реализуют Area и Perimeter.", "Отсортировать List<IShape> по возрастанию площади."];
    /// <summary>Показывает исходный и отсортированный списки фигур.</summary>
    public void Run()
    {
        List<IShape> shapes = [new Circle(1), new Rectangle(2, 3), new Triangle(3, 4, 5), new Circle(2), new Rectangle(1, 5)];
        Print("До сортировки", shapes); shapes.Sort((left, right) => left.Area().CompareTo(right.Area())); Print("После сортировки", shapes);
    }
    private static void Print(string title, IEnumerable<IShape> shapes) { Console.WriteLine(title); foreach (IShape shape in shapes) Console.WriteLine($"{shape.Name}: S={shape.Area():F2}, P={shape.Perimeter():F2}"); }
}
