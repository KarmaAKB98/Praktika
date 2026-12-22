using CSharpPracticum.Common;
using System.Diagnostics;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Сравнивает вставку в List и LinkedList.</summary>
public sealed class Task38_ListLinkedList : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "List<T> vs LinkedList<T>";
    /// <summary>Описание задания.</summary>
    public string Description => "Вставить тысячу элементов в середину двух коллекций по сто тысяч.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Замерить Stopwatch.", "Объяснить стоимость поиска и вставки."];
    /// <summary>Запускает сравнение.</summary>
    public void Run() { List<int> list=Enumerable.Range(0,100_000).ToList(); LinkedList<int> linked=new(list); Stopwatch watch=Stopwatch.StartNew(); for(int i=0;i<1_000;i++) list.Insert(list.Count/2,-i); watch.Stop(); long listMs=watch.ElapsedMilliseconds; LinkedListNode<int> middle=linked.First!; for(int i=0;i<50_000;i++) middle=middle.Next!; watch.Restart(); for(int i=0;i<1_000;i++) linked.AddBefore(middle,-i); watch.Stop(); Console.WriteLine($"List: {listMs} мс; LinkedList: {watch.ElapsedMilliseconds} мс."); Console.WriteLine("LinkedList вставляет быстро, если узел уже найден; поиск позиции по индексу требует обхода."); }
}
