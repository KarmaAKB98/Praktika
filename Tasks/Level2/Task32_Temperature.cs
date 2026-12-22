using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Проверяет температуру и пересчитывает градусы Фаренгейта.</summary>
public sealed class Task32_Temperature : ITask
{
    private sealed class Temperature
    {
        private double _celsius;
        public double Celsius
        {
            get => _celsius;
            set { if (value < -273.15) throw new ArgumentOutOfRangeException(nameof(value), "Температура ниже абсолютного нуля."); _celsius = value; }
        }
        public double Fahrenheit => Celsius * 9 / 5 + 32;
    }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Свойство Temperature с валидацией";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Запретить температуру ниже абсолютного нуля и вычислять Фаренгейты.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Celsius ниже −273.15 вызывает ArgumentOutOfRangeException.", "Fahrenheit доступно только для чтения."];
    /// <summary>Показывает допустимое и недопустимое присваивание.</summary>
    public void Run()
    {
        Temperature temperature = new() { Celsius = 20 }; Console.WriteLine($"{temperature.Celsius} °C = {temperature.Fahrenheit:F1} °F");
        try { temperature.Celsius = -300; } catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
    }
}
