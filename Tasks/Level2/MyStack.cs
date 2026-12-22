namespace CSharpPracticum.Tasks.Level2;

/// <summary>Представляет стек с динамически расширяемым массивом.</summary>
public sealed class MyStack<T>
{
    private T?[] _items = new T?[4];
    /// <summary>Возвращает количество элементов.</summary>
    public int Count { get; private set; }
    /// <summary>Показывает, пуст ли стек.</summary>
    public bool IsEmpty => Count == 0;
    /// <summary>Добавляет элемент на вершину стека.</summary>
    public void Push(T item) { EnsureCapacity(); _items[Count++] = item; }
    /// <summary>Возвращает и удаляет верхний элемент.</summary>
    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст.");
        int index = --Count; T item = _items[index]!; _items[index] = default; return item;
    }
    /// <summary>Возвращает верхний элемент без удаления.</summary>
    public T Peek() => IsEmpty ? throw new InvalidOperationException("Стек пуст.") : _items[Count - 1]!;
    private void EnsureCapacity() { if (Count == _items.Length) Array.Resize(ref _items, _items.Length * 2); }
}
