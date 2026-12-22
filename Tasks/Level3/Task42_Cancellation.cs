using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Демонстрирует отмену операции через CancellationToken.</summary>
public sealed class Task42_Cancellation : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "CancellationToken — отмена операции";
    /// <summary>Описание задания.</summary>
    public string Description => "Отменить цикл задержек через две секунды.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Десять задержек по 500 мс.", "Обработать OperationCanceledException."];
    /// <summary>Запускает операцию и отменяет её.</summary>
    public void Run() => RunAsync().GetAwaiter().GetResult();
    private static async Task RunAsync() { using CancellationTokenSource source=new(); Task operation=LongOperationAsync(source.Token); await Task.Delay(2_000); source.Cancel(); try { await operation; } catch(OperationCanceledException) { Console.WriteLine("Операция отменена."); } }
    private static async Task LongOperationAsync(CancellationToken token) { for(int i=0;i<10;i++) { await Task.Delay(500,token); Console.WriteLine($"Шаг {i+1}"); } }
}
