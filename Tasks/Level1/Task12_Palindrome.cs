using CSharpPracticum.Common;
using System.Text;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Проверяет строку на палиндром без учёта регистра и пунктуации.</summary>
public sealed class Task12_Palindrome : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Палиндром";
    /// <summary>Возвращает описание задания.</summary>
    public string Description => "Проверить, читается ли строка одинаково слева направо и справа налево.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Игнорировать регистр, пробелы и знаки пунктуации.", "Не использовать LINQ Reverse.", "Пустая строка считается палиндромом."];
    /// <summary>Запускает решение задания.</summary>
    public void Run()
    {
        Console.Write("Введите строку: "); string input = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(IsPalindrome(input) ? "Это палиндром." : "Это не палиндром.");
    }
    private static bool IsPalindrome(string input)
    {
        StringBuilder normalized = new();
        foreach (char character in input.ToLowerInvariant()) if (char.IsLetterOrDigit(character)) normalized.Append(character);
        for (int left = 0, right = normalized.Length - 1; left < right; left++, right--)
            if (normalized[left] != normalized[right]) return false;
        return true;
    }
}
