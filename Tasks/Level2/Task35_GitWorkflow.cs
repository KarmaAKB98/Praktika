using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Показывает команды Git-сценария задания 35.</summary>
public sealed class Task35_GitWorkflow : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Git: .gitignore, PR и rebase";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Показывает последовательность действий для ветки, Pull Request и интерактивного rebase.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Добавить .gitignore и .editorconfig.", "Создать и слить PR из feature/task-35.", "Сжать три коммита через git rebase -i и сохранить git log."];
    /// <summary>Выводит команды и пояснения Git-сценария.</summary>
    public void Run()
    {
        Console.WriteLine(".gitignore уже содержит bin/, obj/, .vs/ и *.user; добавьте .editorconfig отдельным коммитом:");
        Console.WriteLine("git add .gitignore .editorconfig");
        Console.WriteLine("git commit -m \"chore: add gitignore and editorconfig\"");
        Console.WriteLine("\nВетка и коммиты задания:");
        Console.WriteLine("git switch -c feature/task-35");
        Console.WriteLine("# Сделайте 2–3 изменения и коммита, например feat: task 35 - add formatting config");
        Console.WriteLine("git push -u origin feature/task-35");
        Console.WriteLine("gh pr create --base main --head feature/task-35 --title \"feat: complete task 35\" --body \"Add project formatting and Git workflow notes. Build checked.\"");
        Console.WriteLine("gh pr merge feature/task-35 --merge");
        Console.WriteLine("\nПроверка интерактивного rebase:");
        Console.WriteLine("git switch main");
        Console.WriteLine("git switch -c feature/rebase-demo");
        Console.WriteLine("# Сделайте три небольших коммита");
        Console.WriteLine("git rebase -i HEAD~3");
        Console.WriteLine("# Оставьте первый commit как pick, следующие пометьте squash или s, сохраните и закройте редактор.");
        Console.WriteLine("git log --oneline");
        Console.WriteLine("# Перенесите вывод git log --oneline в раздел Task 35 файла git-notes.md.");
        Console.WriteLine("\nКоманды показываются для самостоятельного выполнения; ничего не отправлено на GitHub.");
    }
}
