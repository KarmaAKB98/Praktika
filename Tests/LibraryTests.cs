using CSharpPracticum.Tasks.Level3;

namespace CSharpPracticum.Tests;

/// <summary>Проверяет ключевые сценарии выдачи и возврата книг.</summary>
public sealed class LibraryTests
{
    /// <summary>Доступная книга после выдачи становится недоступна.</summary>
    [Fact]
    public void BorrowAvailableBook_MarksBookUnavailableAndAddsItToReader()
    {
        Library library = new(); Reader reader = new("Анна"); Book book = new("Книга", "Автор");
        library.Borrow(book, reader);
        Assert.False(book.IsAvailable); Assert.Contains(book, reader.BorrowedBooks);
    }

    /// <summary>Возвращённая книга снова доступна.</summary>
    [Fact]
    public void ReturnBorrowedBook_MarksBookAvailableAndRemovesItFromReader()
    {
        Library library = new(); Reader reader = new("Анна"); Book book = new("Книга", "Автор");
        library.Borrow(book, reader); library.Return(book, reader);
        Assert.True(book.IsAvailable); Assert.Empty(reader.BorrowedBooks);
    }

    /// <summary>Нельзя выдать уже выданную книгу другому читателю.</summary>
    [Fact]
    public void BorrowBookTwice_Throws()
    {
        Library library = new(); Book book = new("Книга", "Автор");
        library.Borrow(book, new Reader("Анна"));
        Assert.Throws<InvalidOperationException>(() => library.Borrow(book, new Reader("Борис")));
    }

    /// <summary>Читатель не может получить четвёртую книгу.</summary>
    [Fact]
    public void BorrowFourthBook_ThrowsAndKeepsThreeBooks()
    {
        Library library = new(); Reader reader = new("Анна");
        for (int index = 1; index <= 3; index++) library.Borrow(new Book($"Книга {index}", "Автор"), reader);
        Assert.Throws<InvalidOperationException>(() => library.Borrow(new Book("Книга 4", "Автор"), reader));
        Assert.Equal(3, reader.BorrowedBooks.Count);
    }

    /// <summary>Нельзя вернуть книгу, которая не числится за читателем.</summary>
    [Fact]
    public void ReturnUnborrowedBook_Throws()
    {
        Library library = new();
        Assert.Throws<InvalidOperationException>(() => library.Return(new Book("Книга", "Автор"), new Reader("Анна")));
    }

    /// <summary>После возврата читатель может взять книгу на освободившееся место.</summary>
    [Fact]
    public void ReturnBook_AllowsReaderToBorrowAnother()
    {
        Library library = new(); Reader reader = new("Анна"); Book first = new("Первая", "Автор");
        library.Borrow(first, reader); library.Return(first, reader);
        Book next = new("Следующая", "Автор"); library.Borrow(next, reader);
        Assert.Single(reader.BorrowedBooks); Assert.Same(next, reader.BorrowedBooks[0]);
    }
}
