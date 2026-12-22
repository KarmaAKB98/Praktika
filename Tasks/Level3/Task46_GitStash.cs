using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Показывает команды git stash.</summary>
public sealed class Task46_GitStash : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Git: stash и stash pop";
    /// <summary>Описание задания.</summary>
    public string Description => "Временно убрать незакоммиченные изменения и восстановить их.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Проверить stash list до и после pop.", "Записать вывод в git-notes.md."];
    /// <summary>Выводит команды для stash-сценария.</summary>
    public void Run() { Console.WriteLine("git switch -c feature/stash-demo"); Console.WriteLine("# Измените отслеживаемый файл, не создавая коммит"); Console.WriteLine("git stash push -m \"task 46 work\""); Console.WriteLine("git stash list"); Console.WriteLine("git switch main"); Console.WriteLine("git switch feature/stash-demo"); Console.WriteLine("git stash pop"); Console.WriteLine("git stash list"); Console.WriteLine("Скопируйте вывод до и после в git-notes.md."); }
}
