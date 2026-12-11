using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Показывает пошаговый сценарий базовой работы с Git.</summary>
public sealed class Task15_GitBasics : ITask
{
    /// <inheritdoc />
    public string Title => "Git: репозиторий, ветка, merge и конфликт";
    /// <inheritdoc />
    public string Description => "Выполнить учебный сценарий Git: коммиты, feature-ветка, слияние и разрешение конфликта README.";
    /// <inheritdoc />
    public string[] Requirements => ["Создать локальный репозиторий и сделать осмысленные коммиты.", "Создать feature/git-basics и влить её в main.", "Смоделировать конфликт README, разрешить его и сохранить git log в git-notes.md."];
    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine("Выполняйте команды в отдельной учебной папке с README.md. Команды ниже являются инструкцией; приложение не меняет ваш Git-репозиторий автоматически.");
        Console.WriteLine("\n1. Создайте репозиторий и первые коммиты:");
        Console.WriteLine("git init -b main");
        Console.WriteLine("git add README.md");
        Console.WriteLine("git commit -m \"docs: task 15 - add initial readme\"");
        Console.WriteLine("# Измените README.md и повторите add/commit с новым сообщением");
        Console.WriteLine("\n2. Создайте ветку, внесите изменение и выполните merge:");
        Console.WriteLine("git switch -c feature/git-basics");
        Console.WriteLine("# Измените README.md, затем:");
        Console.WriteLine("git add README.md");
        Console.WriteLine("git commit -m \"feat: task 15 - add feature notes\"");
        Console.WriteLine("git switch main");
        Console.WriteLine("git merge feature/git-basics");
        Console.WriteLine("\n3. Создайте конфликт: поменяйте одну и ту же строку README в двух ветках:");
        Console.WriteLine("git switch -c feature/conflict");
        Console.WriteLine("# В README напишите вариант строки из feature-ветки, затем commit");
        Console.WriteLine("git add README.md && git commit -m \"docs: task 15 - change readme in feature\"");
        Console.WriteLine("git switch main");
        Console.WriteLine("# Измените ту же строку на другой текст и сделайте commit");
        Console.WriteLine("git add README.md && git commit -m \"docs: task 15 - change readme in main\"");
        Console.WriteLine("git merge feature/conflict");
        Console.WriteLine("# Откройте README, вручную объедините версии и удалите маркеры <<<<<<<, =======, >>>>>>>");
        Console.WriteLine("git add README.md");
        Console.WriteLine("git commit -m \"fix: task 15 - resolve readme merge conflict\"");
        Console.WriteLine("\n4. Сохраните историю в git-notes.md:");
        Console.WriteLine("git log --graph --oneline --all");
        Console.WriteLine("git log --graph --oneline --all > git-notes.md");
        Console.WriteLine("\nПроверьте, что в git-notes.md есть граф истории, а в README не осталось маркеров конфликта.");
    }
}
