using BankSystem.Data;
using BankSystem.Logic;
using BankSystem.Model;

namespace BankSystem.Tests.Integration;

public class BankIntegrationTests
{
    private readonly InMemoryAccountRepository repository = new();
    private readonly Bank bank;

    public BankIntegrationTests() => bank = new Bank(repository);

    private static void AssertRejected(ErrorCode code, Action operation) =>
        Assert.Equal(code, Assert.Throws<BankException>(operation).Code);

    // Accounts of AC-08.1 and AC-09.1, which differ only in the customer of the closed account 00000004.
    private void OpenReportAccounts(string closedAccountCustomer)
    {
        bank.OpenAccount("Anna Berger", "100.00");
        bank.OpenAccount("Ben Huber", "50.00");
        bank.OpenAccount("Anna Berger");
        bank.SetOverdraftLimit("00000003", "30.50");
        bank.Withdraw("00000003", "30.50");
        bank.OpenAccount(closedAccountCustomer);
        bank.CloseAccount("00000004");
    }

    [Fact]
    public void IT01_1_SecondOpeningForSameCustomer_GetsNextIdAndSameName()
    {
        bank.OpenAccount("Anna Berger");
        bank.OpenAccount("ANNA BERGER");

        Assert.Equivalent(new[]
        {
            new Account("00000001", "Anna Berger", 0m, 0m, false),
            new Account("00000002", "Anna Berger", 0m, 0m, false),
        }, repository.FindAll(), strict: true);
    }

    [Fact]
    public void IT01_2_EmptyName_StoresNothing()
    {
        AssertRejected(ErrorCode.EmptyCustomerName, () => bank.OpenAccount(""));

        Assert.Empty(repository.FindAll());
    }

    [Fact]
    public void IT02_1_InitialBalance_IsStored()
    {
        bank.OpenAccount("Anna Berger", "150.75");

        Assert.Equal(new Account("00000001", "Anna Berger", 150.75m, 0m, false), Assert.Single(repository.FindAll()));
    }

    [Fact]
    public void IT02_2_NegativeInitialBalance_StoresNothing()
    {
        AssertRejected(ErrorCode.NegativeAmount, () => bank.OpenAccount("Anna Berger", "-0.01"));

        Assert.Empty(repository.FindAll());
    }

    [Fact]
    public void IT03_1_CloseWithBalanceZero_StoresClosedAccount()
    {
        bank.OpenAccount("Anna Berger");

        bank.CloseAccount("00000001");

        Assert.True(Assert.Single(repository.FindAll()).IsClosed);
    }

    [Fact]
    public void IT03_2_CloseWithBalance_LeavesAccountUnchanged()
    {
        var opened = bank.OpenAccount("Anna Berger", "25.00");

        AssertRejected(ErrorCode.BalanceNotZero, () => bank.CloseAccount("00000001"));

        Assert.Equal(opened, Assert.Single(repository.FindAll()));
    }

    [Fact]
    public void IT04_1_GetAccount_ReturnsStoredAccount()
    {
        bank.OpenAccount("Anna Berger");

        Assert.Equal(Assert.Single(repository.FindAll()), bank.GetAccount("00000001"));
    }

    [Fact]
    public void IT04_2_GetUnknownAccount_IsRejected()
    {
        bank.OpenAccount("Anna Berger");

        AssertRejected(ErrorCode.AccountNotFound, () => bank.GetAccount("00000002"));
    }

    [Fact]
    public void IT05_1_Deposit_StoresNewBalance()
    {
        bank.OpenAccount("Anna Berger", "100.00");

        bank.Deposit("00000001", "50.25");

        Assert.Equal(150.25m, Assert.Single(repository.FindAll()).Balance);
    }

    [Fact]
    public void IT05_2_DepositOnClosedAccount_LeavesAccountUnchanged()
    {
        bank.OpenAccount("Anna Berger");
        var closed = bank.CloseAccount("00000001");

        AssertRejected(ErrorCode.AccountClosed, () => bank.Deposit("00000001", "10.00"));

        Assert.Equal(closed, Assert.Single(repository.FindAll()));
    }

    [Fact]
    public void IT06_1_WithdrawalWithinLimit_StoresNewBalance()
    {
        bank.OpenAccount("Anna Berger", "100.00");
        bank.SetOverdraftLimit("00000001", "200.00");

        bank.Withdraw("00000001", "300.00");

        Assert.Equal(-200.00m, Assert.Single(repository.FindAll()).Balance);
    }

    [Fact]
    public void IT06_2_WithdrawalBeyondLimit_LeavesAccountUnchanged()
    {
        bank.OpenAccount("Anna Berger", "100.00");
        var account = bank.SetOverdraftLimit("00000001", "200.00");

        AssertRejected(ErrorCode.OverdraftLimitExceeded, () => bank.Withdraw("00000001", "300.01"));

        Assert.Equal(account, Assert.Single(repository.FindAll()));
    }

    [Fact]
    public void IT07_1_Limit_StoresNewLimit()
    {
        bank.OpenAccount("Anna Berger");

        bank.SetOverdraftLimit("00000001", "500.00");

        Assert.Equal(500.00m, Assert.Single(repository.FindAll()).OverdraftLimit);
    }

    [Fact]
    public void IT07_2_LimitBelowBalance_LeavesAccountUnchanged()
    {
        bank.OpenAccount("Anna Berger");
        bank.SetOverdraftLimit("00000001", "500.00");
        var account = bank.Withdraw("00000001", "300.00");

        AssertRejected(ErrorCode.LimitBelowBalance, () => bank.SetOverdraftLimit("00000001", "299.99"));

        Assert.Equal(account, Assert.Single(repository.FindAll()));
    }

    [Fact]
    public void IT08_1_CustomerReport_ListsOpenAccountsOfCustomer()
    {
        OpenReportAccounts("Anna Berger");

        var report = bank.GetCustomerReport("Anna Berger");

        Assert.Equal(
            [new Account("00000001", "Anna Berger", 100.00m, 0m, false), new Account("00000003", "Anna Berger", -30.50m, 30.50m, false)],
            report.Accounts);
        Assert.Equal(69.50m, report.Total);
    }

    [Fact]
    public void IT08_2_CustomerReportForUnknownName_IsRejected()
    {
        bank.OpenAccount("Anna Berger");

        AssertRejected(ErrorCode.UnknownCustomer, () => bank.GetCustomerReport("Clara Novak"));
    }

    [Fact]
    public void IT09_1_BankReport_ListsAllOpenAccounts()
    {
        OpenReportAccounts("Ben Huber");

        var report = bank.GetBankReport();

        Assert.Equal(
            [
                new Account("00000001", "Anna Berger", 100.00m, 0m, false),
                new Account("00000002", "Ben Huber", 50.00m, 0m, false),
                new Account("00000003", "Anna Berger", -30.50m, 30.50m, false),
            ],
            report.Accounts);
        Assert.Equal(119.50m, report.Total);
    }
}
