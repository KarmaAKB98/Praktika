namespace CSharpPracticum.Tasks.Level3;

/// <summary>Представляет книгу библиотечного каталога.</summary>
public sealed class Book(string title, string author)
{
    /// <summary>Название книги.</summary>
    public string Title { get; } = title;
    /// <summary>Автор книги.</summary>
    public string Author { get; } = author;
    /// <summary>Показывает, доступна ли книга.</summary>
    public bool IsAvailable { get; internal set; } = true;
    /// <summary>Возвращает отображаемое название.</summary>
    public override string ToString() => $"{Title} — {Author}";
}

/// <summary>Представляет читателя библиотеки.</summary>
public sealed class Reader(string name)
{
    /// <summary>Имя читателя.</summary>
    public string Name { get; } = name;
    /// <summary>Возвращает выданные читателю книги.</summary>
    public IReadOnlyList<Book> BorrowedBooks => _borrowedBooks;
    private readonly List<Book> _borrowedBooks = [];
    internal void Add(Book book) => _borrowedBooks.Add(book);
    internal bool Remove(Book book) => _borrowedBooks.Remove(book);
}

/// <summary>Управляет выдачей и возвратом библиотечных книг.</summary>
public sealed class Library
{
    /// <summary>Выдаёт читателю доступную книгу с учётом лимита.</summary>
    public void Borrow(Book book, Reader reader)
    {
        ArgumentNullException.ThrowIfNull(book); ArgumentNullException.ThrowIfNull(reader);
        if (!book.IsAvailable) throw new InvalidOperationException("Книга уже выдана.");
        if (reader.BorrowedBooks.Count >= 3) throw new InvalidOperationException("Читатель уже взял максимум три книги.");
        book.IsAvailable = false; reader.Add(book);
    }
    /// <summary>Принимает книгу обратно от читателя.</summary>
    public void Return(Book book, Reader reader)
    {
        ArgumentNullException.ThrowIfNull(book); ArgumentNullException.ThrowIfNull(reader);
        if (!reader.Remove(book)) throw new InvalidOperationException("Эта книга не числится за читателем.");
        book.IsAvailable = true;
    }
}
