using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Демонстрирует собственные стек и очередь.</summary>
public sealed class Task19_CustomCollections : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Свой стек и очередь на массиве";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Проверить стек и очередь на добавлении, чтении и удалении элементов.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Коллекции расширяют массив вдвое.", "Удаление из пустой коллекции бросает InvalidOperationException."];
    /// <summary>Запускает сценарии работы коллекций.</summary>
    public void Run()
    {
        MyStack<int> stack = new(); foreach (int value in new[] { 1, 2, 3, 4, 5 }) stack.Push(value);
        Console.WriteLine($"Стек: Peek={stack.Peek()}, Pop={stack.Pop()}, Count={stack.Count}");
        MyQueue<int> queue = new(); foreach (int value in new[] { 1, 2, 3, 4, 5 }) queue.Enqueue(value);
        Console.WriteLine($"Очередь: Peek={queue.Peek()}, Dequeue={queue.Dequeue()}, Count={queue.Count}");
        try { new MyStack<int>().Pop(); } catch (InvalidOperationException ex) { Console.WriteLine($"Пустой стек: {ex.Message}"); }
        try { new MyQueue<int>().Dequeue(); } catch (InvalidOperationException ex) { Console.WriteLine($"Пустая очередь: {ex.Message}"); }
    }
}
