namespace BankSystem.Model;

public record Account(string Id, string CustomerName, decimal Balance, decimal OverdraftLimit, bool IsClosed);
