using CSharpPracticum.Common;
using System.Diagnostics;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Сравнивает последовательное выполнение с Task.WhenAll.</summary>
public sealed class Task41_WhenAll : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Task.WhenAll — десять задач";
    /// <summary>Описание задания.</summary>
    public string Description => "Сравнить десять последовательных задержек с параллельным ожиданием.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Каждая задача ждёт 500 мс.", "Сравнить время и результаты."];
    /// <summary>Запускает два варианта выполнения.</summary>
    public void Run() => RunAsync().GetAwaiter().GetResult();
    private static async Task RunAsync() { Stopwatch watch=Stopwatch.StartNew(); List<int> sequential=[]; for(int id=1;id<=10;id++) sequential.Add(await WorkAsync(id)); watch.Stop(); long sequentialMs=watch.ElapsedMilliseconds; watch.Restart(); int[] parallel=await Task.WhenAll(Enumerable.Range(1,10).Select(WorkAsync)); watch.Stop(); Console.WriteLine($"Последовательно: {sequentialMs} мс; параллельно: {watch.ElapsedMilliseconds} мс; равны: {sequential.SequenceEqual(parallel)}"); }
    private static async Task<int> WorkAsync(int id) { await Task.Delay(500); return id; }
}
