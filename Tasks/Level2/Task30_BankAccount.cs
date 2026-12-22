using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Демонстрирует банковский счёт и пользовательское исключение.</summary>
public sealed class Task30_BankAccount : ITask
{
    private sealed class InsufficientFundsException(string message) : Exception(message);
    private sealed class BankAccount(decimal balance)
    {
        private decimal _balance = balance;
        public decimal Balance => _balance;
        public void Deposit(decimal amount) { if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount)); _balance += amount; }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > _balance) throw new InsufficientFundsException("Недостаточно средств на счёте.");
            _balance -= amount;
        }
    }
    /// <summary>Возвращает название задания.</summary>
    public string Title => "BankAccount и своё исключение";
    /// <summary>Объясняет цель задания.</summary>
    public string Description => "Внести и снять деньги, обработав попытку снять больше баланса.";
    /// <summary>Возвращает требования задания.</summary>
    public string[] Requirements => ["Баланс закрыт внутри BankAccount.", "Недостаток средств вызывает InsufficientFundsException."];
    /// <summary>Демонстрирует успешное и неуспешное снятие.</summary>
    public void Run()
    {
        BankAccount account = new(100m); account.Deposit(50m); account.Withdraw(30m); Console.WriteLine($"После снятия: {account.Balance:C2}");
        try { account.Withdraw(500m); } catch (InsufficientFundsException ex) { Console.WriteLine($"Операция отклонена: {ex.Message}; баланс {account.Balance:C2}"); }
    }
}
