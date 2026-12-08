using System.Globalization;
using System.Text.RegularExpressions;
using BankSystem.Data;
using BankSystem.Model;

namespace BankSystem.Logic;

public class Bank(IAccountRepository repository) : IBank
{
    public Account OpenAccount(string customerName) => Open(TrimmedName(customerName), 0m);

    public Account OpenAccount(string customerName, string initialBalance)
    {
        var name = TrimmedName(customerName);
        return Open(name, NonNegativeAmount(initialBalance));
    }

    public Account GetAccount(string accountId) => Find(accountId);

    public Account CloseAccount(string accountId)
    {
        var account = FindOpen(accountId);
        if (account.Balance != 0m)
            throw new BankException(ErrorCode.BalanceNotZero, $"Account {account.Id} cannot be closed with balance {FormatAmount(account.Balance)}.");
        return Update(account with { IsClosed = true });
    }

    public Account Deposit(string accountId, string amount)
    {
        var account = FindOpen(accountId);
        return Update(account with { Balance = account.Balance + PositiveAmount(amount) });
    }

    public Account Withdraw(string accountId, string amount)
    {
        var account = FindOpen(accountId);
        var balance = account.Balance - PositiveAmount(amount);
        if (balance < -account.OverdraftLimit)
            throw new BankException(ErrorCode.OverdraftLimitExceeded,
                $"Withdrawal exceeds the overdraft limit of account {account.Id}: balance {FormatAmount(account.Balance)}, overdraft limit {FormatAmount(account.OverdraftLimit)}.");
        return Update(account with { Balance = balance });
    }

    public Account SetOverdraftLimit(string accountId, string limit)
    {
        var account = FindOpen(accountId);
        var overdraftLimit = NonNegativeAmount(limit);
        if (account.Balance < -overdraftLimit)
            throw new BankException(ErrorCode.LimitBelowBalance,
                $"Overdraft limit {FormatAmount(overdraftLimit)} does not cover balance {FormatAmount(account.Balance)} of account {account.Id}.");
        return Update(account with { OverdraftLimit = overdraftLimit });
    }

    public Report GetCustomerReport(string customerName)
    {
        var name = TrimmedName(customerName);
        var accounts = repository.FindAll().Where(a => IsCustomer(a, name)).ToList();
        if (accounts.Count == 0)
            throw new BankException(ErrorCode.UnknownCustomer, $"No account was opened for customer {name}.");
        return ReportOf(accounts);
    }

    public Report GetBankReport() => ReportOf(repository.FindAll());

    private static Report ReportOf(IEnumerable<Account> accounts)
    {
        var open = accounts.Where(a => !a.IsClosed).OrderBy(a => a.Id, StringComparer.Ordinal).ToList();
        return new Report(open, open.Sum(a => a.Balance));
    }

    private static bool IsCustomer(Account account, string name) =>
        string.Equals(account.CustomerName, name, StringComparison.OrdinalIgnoreCase);

    private Account Open(string name, decimal balance)
    {
        var accounts = repository.FindAll();
        var lastId = accounts.Select(a => int.Parse(a.Id, CultureInfo.InvariantCulture)).DefaultIfEmpty().Max();
        var customer = accounts.FirstOrDefault(a => IsCustomer(a, name));
        var account = new Account((lastId + 1).ToString("D8", CultureInfo.InvariantCulture), customer?.CustomerName ?? name, balance, 0m, false);
        repository.Add(account);
        return account;
    }

    private Account Find(string accountId)
    {
        if (!Regex.IsMatch(accountId, @"^[0-9]{8}\z") || accountId == "00000000")
            throw new BankException(ErrorCode.InvalidAccountId, "Account ID must be 8 digits and not 00000000.");
        return repository.FindById(accountId)
            ?? throw new BankException(ErrorCode.AccountNotFound, $"Account {accountId} does not exist.");
    }

    private Account FindOpen(string accountId)
    {
        var account = Find(accountId);
        return account.IsClosed ? throw new BankException(ErrorCode.AccountClosed, $"Account {account.Id} is closed.") : account;
    }

    private Account Update(Account account)
    {
        repository.Update(account);
        return account;
    }

    private static string TrimmedName(string customerName)
    {
        var name = customerName.Trim();
        return name.Length > 0 ? name : throw new BankException(ErrorCode.EmptyCustomerName, "Customer name must not be empty.");
    }

    private static decimal ParseAmount(string text)
    {
        // The pattern fixes the format; TryParse fails only for values outside the range of decimal.
        if (!Regex.IsMatch(text, @"^-?[0-9]+(\.[0-9]{1,2})?\z")
            || !decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount))
            throw new BankException(ErrorCode.InvalidAmount, "Amount must be a number with \".\" and at most two decimals.");
        return amount;
    }

    private static decimal NonNegativeAmount(string text)
    {
        var amount = ParseAmount(text);
        return amount < 0m ? throw new BankException(ErrorCode.NegativeAmount, "Amount must not be negative.") : amount;
    }

    private static decimal PositiveAmount(string text)
    {
        var amount = ParseAmount(text);
        return amount > 0m ? amount : throw new BankException(ErrorCode.AmountNotPositive, "Amount must be greater than 0.00.");
    }

    private static string FormatAmount(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);
}
