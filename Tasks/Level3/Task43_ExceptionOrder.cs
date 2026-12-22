using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Показывает несколько catch и порядок их обработки.</summary>
public sealed class Task43_ExceptionOrder : ITask
{
    private sealed class CustomException(string message) : Exception(message);
    /// <summary>Название задания.</summary>
    public string Title => "Порядок catch и finally";
    /// <summary>Описание задания.</summary>
    public string Description => "Обработать три вида исключений отдельными ветками.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Сначала ловить частные исключения.", "Показать finally для каждого случая."];
    /// <summary>Запускает три сценария ошибок.</summary>
    public void Run() { foreach(string mode in new[]{"format","divide","custom"}) { try { Trigger(mode); } catch(FormatException ex) { Console.WriteLine($"FormatException: {ex.Message}"); } catch(DivideByZeroException ex) { Console.WriteLine($"DivideByZeroException: {ex.Message}"); } catch(CustomException ex) { Console.WriteLine($"CustomException: {ex.Message}"); } finally { Console.WriteLine("Завершено."); } } }
    private static void Trigger(string mode) { if(mode=="format") _=int.Parse("abc"); else if(mode=="divide") { int zero=0; _=10/zero; } else throw new CustomException("Пример пользовательской ошибки."); }
}
