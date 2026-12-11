using CSharpPracticum.Common;
using System.Globalization;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Вычисляет возраст по дате рождения.</summary>
public sealed class Task14_AgeCalculator : ITask
{
    /// <inheritdoc />
    public string Title => "Возраст по дате рождения";
    /// <inheritdoc />
    public string Description => "Рассчитать полные годы, месяцы и дни между датой рождения и сегодняшним днём.";
    /// <inheritdoc />
    public string[] Requirements => ["Проверить дату через DateTime.TryParse.", "Учесть, наступил ли день рождения в этом году.", "Сообщить об ошибке при некорректной или будущей дате."];
    /// <inheritdoc />
    public void Run()
    {
        Console.Write("Введите дату рождения (например, 31.12.2000): ");
        string input = Console.ReadLine() ?? string.Empty;
        if (!DateTime.TryParse(input, CultureInfo.GetCultureInfo("ru-RU"), DateTimeStyles.None, out DateTime birthDate))
        { Console.WriteLine("Некорректная дата."); return; }
        DateTime today = DateTime.Today; birthDate = birthDate.Date;
        if (birthDate > today) { Console.WriteLine("Дата рождения не может быть в будущем."); return; }
        int years = today.Year - birthDate.Year;
        if (birthDate.AddYears(years) > today) years--;
        DateTime anniversary = birthDate.AddYears(years);
        int months = (today.Year - anniversary.Year) * 12 + today.Month - anniversary.Month;
        if (anniversary.AddMonths(months) > today) months--;
        DateTime monthAnniversary = anniversary.AddMonths(months);
        int days = (today - monthAnniversary).Days;
        Console.WriteLine($"Возраст: {years} лет, {months} месяцев, {days} дней.");
    }
}
