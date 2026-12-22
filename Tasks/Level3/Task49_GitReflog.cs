using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Показывает восстановление коммита через reflog.</summary>
public sealed class Task49_GitReflog : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Git: восстановление через reflog";
    /// <summary>Описание задания.</summary>
    public string Description => "Отменить тестовый локальный коммит и вернуть его по записи reflog.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Выполнять только в отдельной учебной ветке.", "Записать reflog и итоговый log."];
    /// <summary>Выводит последовательность reflog-команд.</summary>
    public void Run() { Console.WriteLine("git switch -c feature/reflog-demo"); Console.WriteLine("# Сделайте тестовый коммит"); Console.WriteLine("git reset --hard HEAD~1"); Console.WriteLine("git reflog"); Console.WriteLine("git reset --hard <hash>"); Console.WriteLine("git reflog"); Console.WriteLine("git log --oneline"); Console.WriteLine("Сохраните выводы в git-notes.md."); }
}
