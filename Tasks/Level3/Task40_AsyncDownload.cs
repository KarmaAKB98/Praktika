using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Показывает async/await и обработку ошибки.</summary>
public sealed class Task40_AsyncDownload : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "async/await и исключения";
    /// <summary>Описание задания.</summary>
    public string Description => "Эмулировать загрузку и поймать ошибку пустого адреса.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Использовать async Task и Task.Delay.", "Показать удачный и ошибочный вызов."];
    /// <summary>Запускает асинхронные примеры.</summary>
    public void Run() => RunAsync().GetAwaiter().GetResult();
    private static async Task RunAsync() { try { Console.WriteLine(await DownloadAsync("https://example.com/data")); } catch(ArgumentException ex) { Console.WriteLine(ex.Message); } try { Console.WriteLine(await DownloadAsync("")); } catch(ArgumentException ex) { Console.WriteLine($"Ошибка поймана: {ex.Message}"); } }
    private static async Task<string> DownloadAsync(string url) { if(string.IsNullOrWhiteSpace(url)) throw new ArgumentException("Адрес не должен быть пустым.",nameof(url)); await Task.Delay(1_000); return $"Данные с {url} загружены (эмуляция)."; }
}
