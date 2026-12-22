using CSharpPracticum.Common;
using System.Diagnostics;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Сравнивает рекурсивный Fibonacci и мемоизацию.</summary>
public sealed class Task37_FibonacciMemo : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Мемоизация Фибоначчи";
    /// <summary>Описание задания.</summary>
    public string Description => "Сравнить рекурсию без кэша и с Dictionary на N=35.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Замерить время через Stopwatch.", "Сверить результаты."];
    /// <summary>Запускает сравнение времени.</summary>
    public void Run() { const int n = 35; Stopwatch watch = Stopwatch.StartNew(); long plain = Fibonacci(n); watch.Stop(); long plainMs = watch.ElapsedMilliseconds; Dictionary<int,long> memo = new() { [0]=0,[1]=1 }; watch.Restart(); long cached = FibonacciMemo(n,memo); watch.Stop(); Console.WriteLine($"N={n}; рекурсия {plain} за {plainMs} мс; кэш {cached} за {watch.ElapsedMilliseconds} мс."); }
    private static long Fibonacci(int n) => n < 2 ? n : Fibonacci(n-1)+Fibonacci(n-2);
    private static long FibonacciMemo(int n, Dictionary<int,long> memo) { if (memo.TryGetValue(n,out long value)) return value; return memo[n]=FibonacciMemo(n-1,memo)+FibonacciMemo(n-2,memo); }
}
