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
        var balance = ParseAmount(initialBalance);
        if (balance < 0m)
            throw new BankException(ErrorCode.NegativeAmount, "Amount must not be negative.");
        return Open(name, balance);
    }

    public Account GetAccount(string accountId) => Find(accountId);

    public Account CloseAccount(string accountId)
    {
        var account = Find(accountId);
        if (account.IsClosed)
            throw new BankException(ErrorCode.AccountClosed, $"Account {account.Id} is closed.");
        if (account.Balance != 0m)
            throw new BankException(ErrorCode.BalanceNotZero, $"Account {account.Id} cannot be closed with balance {FormatAmount(account.Balance)}.");
        var closed = account with { IsClosed = true };
        repository.Update(closed);
        return closed;
    }

    private Account Open(string name, decimal balance)
    {
        var accounts = repository.FindAll();
        var lastId = accounts.Select(a => int.Parse(a.Id, CultureInfo.InvariantCulture)).DefaultIfEmpty().Max();
        var customer = accounts.FirstOrDefault(a => string.Equals(a.CustomerName, name, StringComparison.OrdinalIgnoreCase));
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

    private static string FormatAmount(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);
}
