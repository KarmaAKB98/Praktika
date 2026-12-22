using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Создаёт квадратную матрицу и суммирует её главную диагональ.</summary>
public sealed class Task11_MatrixDiagonal : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Диагональ матрицы N×N";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Заполнить случайными числами квадратную матрицу, вывести её и сумму главной диагонали.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Размер N не меньше 2.", "Сумму вычислить без LINQ в одном цикле for."];
    /// <summary>Запускает решение задания.</summary>
    public void Run()
    {
        int size = ConsoleHelper.ReadInt("Введите размер матрицы N (2–30): ", 2, 30);
        int[,] matrix = new int[size, size]; Random random = new(); long diagonalSum = 0;
        for (int row = 0; row < size; row++)
        for (int column = 0; column < size; column++) matrix[row, column] = random.Next(1, 100);
        Console.WriteLine("Матрица:");
        for (int row = 0; row < size; row++) { for (int column = 0; column < size; column++) Console.Write($"{matrix[row, column],4}"); Console.WriteLine(); }
        for (int index = 0; index < size; index++) diagonalSum += matrix[index, index];
        Console.WriteLine($"Сумма главной диагонали: {diagonalSum}");
    }
}
