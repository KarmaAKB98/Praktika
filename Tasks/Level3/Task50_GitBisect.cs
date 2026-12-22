using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Показывает поиск регрессии через git bisect.</summary>
public sealed class Task50_GitBisect : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Git: поиск ошибки через bisect";
    /// <summary>Описание задания.</summary>
    public string Description => "Найти намеренно сломанный промежуточный коммит в отдельной ветке.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Иметь не менее десяти коммитов.", "Найти плохой коммит, выполнить git bisect reset и сохранить вывод."];
    /// <summary>Выводит команды bisect-сценария.</summary>
    public void Run() { Console.WriteLine("git switch -c feature/bisect-demo"); Console.WriteLine("# Подготовьте 10 коммитов в отдельном учебном файле; один средний коммит содержит известную ошибку"); Console.WriteLine("git bisect start"); Console.WriteLine("git bisect bad"); Console.WriteLine("git bisect good <первый-рабочий-хеш>"); Console.WriteLine("# На каждом checkout проверьте поведение и выполните git bisect good или git bisect bad"); Console.WriteLine("git bisect reset"); Console.WriteLine("Сохраните вывод bisect в git-notes.md."); }
}
