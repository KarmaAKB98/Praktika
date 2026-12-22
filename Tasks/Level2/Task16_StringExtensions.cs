using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Показывает расширения для обработки строк.</summary>
public sealed class Task16_StringExtensions : ITask
{
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Методы расширения для string";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Расширить string методами проверки палиндрома, подсчёта слов и реверса.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Методы public static с первым параметром this string.", "Продемонстрировать вызов на нескольких строках."];
    /// <summary>Демонстрирует методы расширения.</summary>
    public void Run()
    {
        foreach (string text in new[] { "А роза упала на лапу Азора", "hello world", "C#" })
            Console.WriteLine($"{text} | palindrome={text.IsPalindrome()} | words={text.WordCount()} | reverse={text.ReverseString()}");
    }
}

/// <summary>Содержит методы расширения для строк.</summary>
public static class StringExtensions
{
    /// <summary>Проверяет палиндром без учёта регистра, пробелов и пунктуации.</summary>
    public static bool IsPalindrome(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        string clean = new(value.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
        for (int left = 0, right = clean.Length - 1; left < right; left++, right--) if (clean[left] != clean[right]) return false;
        return true;
    }

    /// <summary>Возвращает количество непустых слов в строке.</summary>
    public static int WordCount(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    /// <summary>Возвращает строку с символами в обратном порядке.</summary>
    public static string ReverseString(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        char[] chars = value.ToCharArray();
        for (int left = 0, right = chars.Length - 1; left < right; left++, right--) (chars[left], chars[right]) = (chars[right], chars[left]);
        return new string(chars);
    }
}
