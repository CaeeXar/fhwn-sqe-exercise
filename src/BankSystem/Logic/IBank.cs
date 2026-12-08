using BankSystem.Model;

namespace BankSystem.Logic;

public interface IBank
{
    Account OpenAccount(string customerName);
    Account OpenAccount(string customerName, string initialBalance);
    Account GetAccount(string accountId);
    Account CloseAccount(string accountId);
    Account Deposit(string accountId, string amount);
    Account Withdraw(string accountId, string amount);
    Account SetOverdraftLimit(string accountId, string limit);
    Report GetCustomerReport(string customerName);
    Report GetBankReport();
}
