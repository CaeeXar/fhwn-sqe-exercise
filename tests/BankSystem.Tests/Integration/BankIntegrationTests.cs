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
}
