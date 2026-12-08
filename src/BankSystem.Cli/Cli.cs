using System.Globalization;
using BankSystem.Logic;
using BankSystem.Model;

namespace BankSystem;

public static class Cli
{
    private static readonly string[] Usage =
    [
        "Error: Unknown command or wrong number of arguments.",
        "Usage:",
        "  open <customer name>",
        "  open-balance <initial balance> <customer name>",
        "  show <account id>",
        "  close <account id>",
        "  deposit <account id> <amount>",
        "  withdraw <account id> <amount>",
        "  limit <account id> <overdraft limit>",
        "  customer-report <customer name>",
        "  bank-report",
        "  exit",
    ];

    public static void Run(IBank bank, TextReader input, TextWriter output)
    {
        while (true)
        {
            output.Write("> ");
            var line = input.ReadLine();
            if (line == null)
                return;
            var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                continue;
            if (words is ["exit"])
                return;
            try
            {
                foreach (var text in Execute(bank, line, words))
                    output.WriteLine(text);
            }
            catch (BankException e)
            {
                output.WriteLine($"Error: {e.Message}");
            }
        }
    }

    private static string[] Execute(IBank bank, string line, string[] words) => words switch
    {
        ["open", ..] => [FormatAccount(bank.OpenAccount(CustomerName(line, 1)))],
        ["open-balance", var amount, ..] => [FormatAccount(bank.OpenAccount(CustomerName(line, 2), amount))],
        ["show", var accountId] => [FormatAccount(bank.GetAccount(accountId))],
        ["close", var accountId] => [FormatAccount(bank.CloseAccount(accountId))],
        ["deposit", var accountId, var amount] => [FormatAccount(bank.Deposit(accountId, amount))],
        ["withdraw", var accountId, var amount] => [FormatAccount(bank.Withdraw(accountId, amount))],
        ["limit", var accountId, var limit] => [FormatAccount(bank.SetOverdraftLimit(accountId, limit))],
        ["customer-report", ..] => FormatReport(bank.GetCustomerReport(CustomerName(line, 1))),
        ["bank-report"] => FormatReport(bank.GetBankReport()),
        _ => Usage,
    };

    // The customer name is the rest of the line after the command and its other arguments, so it may contain spaces.
    private static string CustomerName(string line, int wordsBefore)
    {
        var parts = line.Split(' ', wordsBefore + 1, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return parts.Length > wordsBefore ? parts[wordsBefore] : "";
    }

    private static string FormatAccount(Account account) =>
        $"{account.Id} | {account.CustomerName} | balance {FormatAmount(account.Balance)} | overdraft limit {FormatAmount(account.OverdraftLimit)} | {(account.IsClosed ? "closed" : "open")}";

    private static string[] FormatReport(Report report) =>
        [.. report.Accounts.Select(a => $"{a.Id} | {a.CustomerName} | {FormatAmount(a.Balance)}"), $"Total: {FormatAmount(report.Total)}"];

    private static string FormatAmount(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);
}
