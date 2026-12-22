using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Демонстрирует наследование и полиморфизм животных.</summary>
public sealed class Task24_Animals : ITask
{
    private abstract class Animal(string name)
    {
        public string Name { get; } = name;
        public abstract string MakeSound();
        public override string ToString() => $"{GetType().Name}: {Name}";
    }
    private sealed class Dog(string name) : Animal(name) { public override string MakeSound() => "Гав!"; }
    private sealed class Cat(string name) : Animal(name) { public override string MakeSound() => "Мяу!"; }
    private sealed class Bird(string name) : Animal(name) { public override string MakeSound() => "Чирик!"; public string Fly() => $"{Name} летит."; }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "ООП: Animal, Dog, Cat, Bird";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Создать иерархию животных и вызвать переопределённый метод через базовый тип.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Animal абстрактный.", "Dog, Cat, Bird реализуют MakeSound.", "Bird умеет Fly.", "Показать List<Animal>."];
    /// <summary>Демонстрирует полиморфизм.</summary>
    public void Run()
    {
        List<Animal> animals = [new Dog("Шарик"), new Cat("Мурка"), new Bird("Кеша")];
        foreach (Animal animal in animals) Console.WriteLine($"{animal}: {animal.MakeSound()}");
        Console.WriteLine(((Bird)animals[2]).Fly());
    }
}
