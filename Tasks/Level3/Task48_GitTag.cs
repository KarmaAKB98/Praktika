using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Показывает создание и публикацию release-тега.</summary>
public sealed class Task48_GitTag : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Git: аннотированный тег v1.0.0";
    /// <summary>Описание задания.</summary>
    public string Description => "Пометить стабильный коммит и отправить тег в origin.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Создать annotated tag.", "Сохранить git tag и git show в git-notes.md."];
    /// <summary>Выводит команды создания тега.</summary>
    public void Run() { Console.WriteLine("git switch main"); Console.WriteLine("git tag -a v1.0.0 -m \"Release v1.0.0\""); Console.WriteLine("git push origin v1.0.0"); Console.WriteLine("git tag"); Console.WriteLine("git show v1.0.0"); Console.WriteLine("Сохраните вывод в git-notes.md."); }
}
