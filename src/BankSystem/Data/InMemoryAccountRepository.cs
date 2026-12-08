using BankSystem.Model;

namespace BankSystem.Data;

public class InMemoryAccountRepository : IAccountRepository
{
    private readonly Dictionary<string, Account> accounts = [];

    public Account? FindById(string accountId) => accounts.GetValueOrDefault(accountId);

    public IReadOnlyList<Account> FindAll() => [.. accounts.Values];

    public void Add(Account account) => accounts.Add(account.Id, account);

    public void Update(Account account) => accounts[account.Id] = account;
}
