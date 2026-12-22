using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Создаёт уведомления через фабрику.</summary>
public sealed class Task29_Notifications : ITask
{
    private enum NotificationType { Email, Sms, Push }
    private interface INotification { void Send(string message); }
    private sealed class EmailNotification : INotification { public void Send(string message) => Console.WriteLine($"Email отправлен: {message}"); }
    private sealed class SmsNotification : INotification { public void Send(string message) => Console.WriteLine($"SMS отправлено: {message}"); }
    private sealed class PushNotification : INotification { public void Send(string message) => Console.WriteLine($"Push отправлен: {message}"); }
    private static class NotificationFactory
    {
        public static INotification Create(NotificationType type) => type switch
        {
            NotificationType.Email => new EmailNotification(), NotificationType.Sms => new SmsNotification(),
            NotificationType.Push => new PushNotification(), _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "Фабрика уведомлений";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Создать и отправить Email, SMS и Push-уведомления через фабрику.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Фабрика создаёт объект по enum.", "Каждый тип отправляет сообщение."];
    /// <summary>Показывает создание всех типов уведомлений.</summary>
    public void Run() { foreach (NotificationType type in Enum.GetValues<NotificationType>()) NotificationFactory.Create(type).Send("Практикум запущен"); }
}
