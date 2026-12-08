namespace BankSystem.Model;

public record Report(IReadOnlyList<Account> Accounts, decimal Total);
