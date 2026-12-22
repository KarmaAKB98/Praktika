using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Применяет скидки через паттерн «Стратегия».</summary>
public sealed class Task26_DiscountStrategy : ITask
{
    private interface IDiscountStrategy { decimal Apply(decimal price); }
    private sealed class NoDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price; }
    private sealed class VipDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price * 0.90m; }
    private sealed class PromoDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price * 0.80m; }
    private sealed class PriceCalculator(IDiscountStrategy strategy) { public decimal Calculate(decimal price) => strategy.Apply(price); }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Паттерн Стратегия: скидки";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Подставить разные стратегии скидки в калькулятор цены.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Реализовать скидки 0%, 10% и 20%.", "PriceCalculator получает стратегию через конструктор."];
    /// <summary>Считает цену с каждой стратегией.</summary>
    public void Run()
    {
        foreach (IDiscountStrategy strategy in new IDiscountStrategy[] { new NoDiscount(), new VipDiscount(), new PromoDiscount() })
            Console.WriteLine($"{strategy.GetType().Name}: {new PriceCalculator(strategy).Calculate(100m):C2}");
    }
}
