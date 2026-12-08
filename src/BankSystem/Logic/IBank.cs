using BankSystem.Model;

namespace BankSystem.Logic;

public interface IBank
{
    Account OpenAccount(string customerName);
    Account OpenAccount(string customerName, string initialBalance);
    Account GetAccount(string accountId);
    Account CloseAccount(string accountId);
}
