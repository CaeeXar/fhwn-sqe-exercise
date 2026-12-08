using BankSystem.Model;

namespace BankSystem.Data;

public interface IAccountRepository
{
    Account? FindById(string accountId);
    IReadOnlyList<Account> FindAll();
    void Add(Account account);
    void Update(Account account);
}
