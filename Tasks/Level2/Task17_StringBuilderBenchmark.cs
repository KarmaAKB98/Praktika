using System.Diagnostics;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Сравнивает сложение строк и StringBuilder.</summary>
public sealed class Task17_StringBuilderBenchmark : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "StringBuilder vs конкатенация";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Сравнить время создания строки из 10 000 чисел двумя способами.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Замерить оба способа через Stopwatch.", "Проверить совпадение результатов.", "Объяснить преимущество StringBuilder."];
    /// <summary>Запускает сравнение.</summary>
    public void Run()
    {
        const int count = 10_000;
        Stopwatch watch = Stopwatch.StartNew(); string concatenated = string.Empty;
        for (int i = 0; i < count; i++) concatenated += i.ToString() + ",";
        watch.Stop(); long plusMs = watch.ElapsedMilliseconds;
        watch.Restart(); StringBuilder builder = new();
        for (int i = 0; i < count; i++) builder.Append(i).Append(',');
        watch.Stop(); string built = builder.ToString();
        Console.WriteLine($"+: {plusMs} мс; StringBuilder: {watch.ElapsedMilliseconds} мс; результаты равны: {concatenated == built}");
        // StringBuilder переиспользует изменяемый буфер; конкатенация создаёт множество промежуточных строк.
        Console.WriteLine("StringBuilder быстрее на больших объёмах, потому что не создаёт новую строку при каждом добавлении.");
    }
}
