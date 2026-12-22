using CSharpPracticum.Common;
using System.Text;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Показывает освобождение файла через IDisposable.</summary>
public sealed class Task31_DisposableFileWriter : ITask
{
    private sealed class FileWriter : IDisposable
    {
        private readonly StreamWriter _writer;
        public FileWriter(string path) => _writer = new StreamWriter(path, append: false, Encoding.UTF8);
        public void WriteLine(string line) { ObjectDisposedException.ThrowIf(_disposed, this); _writer.WriteLine(line); }
        private bool _disposed;
        public void Dispose() { if (_disposed) return; _writer.Dispose(); _disposed = true; }
    }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "IDisposable и using";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Записать строки в файл в блоке using и using-декларации.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["FileWriter закрывает StreamWriter в Dispose.", "Использовать using и using var."];
    /// <summary>Записывает файл и читает его после освобождения обоих writers.</summary>
    public void Run()
    {
        string path = Path.Combine(Path.GetTempPath(), "practicum-task31.txt");
        using (FileWriter writer = new(path)) writer.WriteLine("Запись через using block");
        WriteWithUsingDeclaration(path);
        Console.WriteLine(File.ReadAllText(path));
    }
    private static void WriteWithUsingDeclaration(string path)
    {
        using FileWriter writer = new(path);
        writer.WriteLine("Запись через using-декларацию");
    }
}
