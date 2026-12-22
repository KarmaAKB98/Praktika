using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Демонстрирует работу библиотеки; unit-тесты находятся в Tests.</summary>
public sealed class Task45_LibraryDemo : ITask
{
    /// <summary>Название задания.</summary>
    public string Title => "Библиотека и unit-тесты";
    /// <summary>Описание задания.</summary>
    public string Description => "Выдать и вернуть книгу, соблюдая доступность и лимит читателя.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Не более трёх книг на читателя.", "Добавлено пять unit-тестов библиотеки."];
    /// <summary>Показывает выдачу, возврат и ограничение.</summary>
    public void Run()
    {
        Library library=new(); Reader reader=new("Алексей"); Book[] books=[new("Книга 1","Автор"),new("Книга 2","Автор"),new("Книга 3","Автор"),new("Книга 4","Автор")];
        for(int i=0;i<3;i++) library.Borrow(books[i],reader);
        try { library.Borrow(books[3],reader); } catch(InvalidOperationException ex) { Console.WriteLine(ex.Message); }
        library.Return(books[0],reader); Console.WriteLine($"У читателя книг: {reader.BorrowedBooks.Count}; первая книга доступна: {books[0].IsAvailable}");
    }
}
