namespace CSharpPracticum.Common;

/// <summary>Единый контракт задания практикума.</summary>
public interface ITask
{
    /// <summary>Возвращает краткое название задания.</summary>
    string Title { get; }

    /// <summary>Возвращает описание задания.</summary>
    string Description { get; }

    /// <summary>Возвращает перечень требований.</summary>
    string[] Requirements { get; }

    /// <summary>Запускает решение задания.</summary>
    void Run();
}
