using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Показывает сценарий интерактивного squash.</summary>
public sealed class Task47_GitSquash : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Git: rebase -i и squash";
    /// <summary>Описание задания.</summary>
    public string Description => "Объединить четыре коммита в один и сохранить историю до и после.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Ветка feature/squash-demo.", "Четыре коммита и git rebase -i HEAD~4."];
    /// <summary>Выводит команды для squash-сценария.</summary>
    public void Run() { Console.WriteLine("git switch -c feature/squash-demo"); Console.WriteLine("# Сделайте четыре маленьких коммита"); Console.WriteLine("git log --oneline -4"); Console.WriteLine("git rebase -i HEAD~4"); Console.WriteLine("# Первый оставьте pick, остальные отметьте squash"); Console.WriteLine("git log --oneline"); Console.WriteLine("Сохраните оба вывода в git-notes.md."); }
}
