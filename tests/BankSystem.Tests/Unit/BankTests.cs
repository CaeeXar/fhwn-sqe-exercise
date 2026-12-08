using System.Globalization;
using BankSystem.Data;
using BankSystem.Logic;
using BankSystem.Model;
using NSubstitute;

namespace BankSystem.Tests.Unit;

public class BankTests
{
    private readonly IAccountRepository repository = Substitute.For<IAccountRepository>();
    private readonly Bank bank;

    public BankTests()
    {
        repository.FindAll().Returns([]);
        bank = new Bank(repository);
    }

    private void GivenAccounts(params Account[] accounts)
    {
        repository.FindAll().Returns(accounts);
        foreach (var account in accounts)
            repository.FindById(account.Id).Returns(account);
    }

    private void AssertRejected(ErrorCode code, Action operation)
    {
        var exception = Assert.Throws<BankException>(operation);
        Assert.Equal(code, exception.Code);
        repository.DidNotReceive().Add(Arg.Any<Account>());
        repository.DidNotReceive().Update(Arg.Any<Account>());
    }

    private static Account Open(string id, string name = "Anna Berger", decimal balance = 0m) =>
        new(id, name, balance, 0m, false);

    private static Account Closed(string id, string name = "Anna Berger") => new(id, name, 0m, 0m, true);

    public static TheoryData<Account[], string> ExistingAccountsAndNextId => new()
    {
        { [Open("00000001"), Closed("00000002")], "00000003" },
        { [Open("00000003"), Open("00000001"), Open("00000002")], "00000004" },
        { Enumerable.Range(1, 9).Select(i => Open(i.ToString("D8"))).ToArray(), "00000010" },
    };

    public static TheoryData<string, decimal> InitialBalances => new()
    {
        { "0.00", 0m },
        { "-0.00", 0m },
        { "0.01", 0.01m },
        { "10", 10m },
        { "10.5", 10.5m },
        { "007.50", 7.50m },
        { "150.75", 150.75m },
        { "79228162514264337593543950335", decimal.MaxValue },
    };

    public static TheoryData<decimal> NonZeroBalances => new() { 25.00m, 0.01m, -0.01m, -10.00m };

    [Fact]
    public void UT01_1_OpenInEmptyBank_GivesFirstAccountWithTrimmedName()
    {
        var account = bank.OpenAccount("  Anna Berger  ");

        var expected = new Account("00000001", "Anna Berger", 0m, 0m, false);
        Assert.Equal(expected, account);
        repository.Received(1).Add(expected);
    }

    [Theory]
    [MemberData(nameof(ExistingAccountsAndNextId))]
    public void UT01_2_NextId_IsHighestIdPlusOne(Account[] existing, string nextId)
    {
        GivenAccounts(existing);

        var account = bank.OpenAccount("Ben Huber");

        Assert.Equal(nextId, account.Id);
        repository.Received(1).Add(account);
    }

    [Theory]
    [InlineData(false, "ANNA BERGER", "Anna Berger")]
    [InlineData(true, "anna berger", "Anna Berger")]
    [InlineData(false, "Ben Huber", "Ben Huber")]
    public void UT01_3_ExistingCustomerName_IsTakenOver(bool existingClosed, string entered, string expectedName)
    {
        GivenAccounts(existingClosed ? Closed("00000001") : Open("00000001"));

        var account = bank.OpenAccount(entered);

        Assert.Equal(new Account("00000002", expectedName, 0m, 0m, false), account);
    }

    [Fact]
    public void UT01_4_CustomerName_IsComparedIndependentOfCulture()
    {
        GivenAccounts(Open("00000001", "Ida Berger"));
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
        try
        {
            Assert.Equal("Ida Berger", bank.OpenAccount("IDA BERGER").CustomerName);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UT01_5_EmptyName_IsRejected(string name)
    {
        AssertRejected(ErrorCode.EmptyCustomerName, () => bank.OpenAccount(name));
    }

    [Theory]
    [MemberData(nameof(InitialBalances))]
    public void UT02_1_InitialBalanceFromZero_OpensAccountWithIt(string initialBalance, decimal expected)
    {
        var account = bank.OpenAccount("Anna Berger", initialBalance);

        Assert.Equal(new Account("00000001", "Anna Berger", expected, 0m, false), account);
        repository.Received(1).Add(account);
    }

    [Theory]
    [InlineData("-0.01")]
    [InlineData("-100.00")]
    public void UT02_2_NegativeInitialBalance_IsRejected(string initialBalance)
    {
        AssertRejected(ErrorCode.NegativeAmount, () => bank.OpenAccount("Anna Berger", initialBalance));
    }

    [Theory]
    [InlineData("10.555")]
    [InlineData("10,50")]
    [InlineData("1,000.00")]
    [InlineData("ten")]
    [InlineData("")]
    [InlineData("+10.00")]
    [InlineData(" 10.00")]
    [InlineData("1 000")]
    [InlineData("10.")]
    [InlineData(".50")]
    [InlineData("１０.５０")]
    [InlineData("79228162514264337593543950336")]
    [InlineData("-79228162514264337593543950336")]
    public void UT02_3_InvalidInitialBalance_IsRejected(string initialBalance)
    {
        AssertRejected(ErrorCode.InvalidAmount, () => bank.OpenAccount("Anna Berger", initialBalance));
    }

    [Theory]
    [InlineData("", "150.75")]
    [InlineData("   ", "150.75")]
    [InlineData("", "ten")]
    public void UT02_4_EmptyNameWithInitialBalance_IsRejected(string name, string initialBalance)
    {
        AssertRejected(ErrorCode.EmptyCustomerName, () => bank.OpenAccount(name, initialBalance));
    }

    [Fact]
    public void UT02_5_InitialBalance_GetsNextIdAndExistingCustomerName()
    {
        GivenAccounts(Open("00000001", "Ben Huber"), Closed("00000002"));

        var account = bank.OpenAccount("anna berger", "10.00");

        Assert.Equal(new Account("00000003", "Anna Berger", 10.00m, 0m, false), account);
        repository.Received(1).Add(account);
    }

    [Fact]
    public void UT03_1_AccountWithBalanceZero_IsClosed()
    {
        GivenAccounts(Open("00000001"));

        var account = bank.CloseAccount("00000001");

        Assert.Equal(Closed("00000001"), account);
        repository.Received(1).Update(account);
    }

    [Theory]
    [MemberData(nameof(NonZeroBalances))]
    public void UT03_2_CloseWithBalanceNotZero_IsRejected(decimal balance)
    {
        GivenAccounts(Open("00000001", balance: balance));

        AssertRejected(ErrorCode.BalanceNotZero, () => bank.CloseAccount("00000001"));
    }

    [Fact]
    public void UT03_3_CloseClosedAccount_IsRejected()
    {
        GivenAccounts(Closed("00000001"));

        AssertRejected(ErrorCode.AccountClosed, () => bank.CloseAccount("00000001"));
    }

    [Theory]
    [InlineData("00000000")]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("1234567a")]
    [InlineData("-1234567")]
    [InlineData(" 1234567")]
    [InlineData("")]
    [InlineData("１２３４５６７８")]
    public void UT03_4_CloseInvalidAccountId_IsRejected(string accountId)
    {
        AssertRejected(ErrorCode.InvalidAccountId, () => bank.CloseAccount(accountId));
        repository.DidNotReceive().FindById(Arg.Any<string>());
    }

    [Theory]
    [InlineData("99999999")]
    [InlineData("00000002")]
    public void UT03_5_CloseUnknownAccount_IsRejected(string accountId)
    {
        GivenAccounts(Open("00000001"));

        AssertRejected(ErrorCode.AccountNotFound, () => bank.CloseAccount(accountId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UT04_1_GetAccount_ReturnsOpenOrClosedAccount(bool isClosed)
    {
        var stored = new Account("00000001", "Anna Berger", 0m, 0m, isClosed);
        GivenAccounts(stored);

        Assert.Equal(stored, bank.GetAccount("00000001"));
        repository.DidNotReceive().Add(Arg.Any<Account>());
        repository.DidNotReceive().Update(Arg.Any<Account>());
    }

    [Theory]
    [InlineData("00000000")]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("1234567a")]
    [InlineData("-1234567")]
    [InlineData(" 1234567")]
    [InlineData("")]
    [InlineData("１２３４５６７８")]
    public void UT04_2_GetInvalidAccountId_IsRejected(string accountId)
    {
        AssertRejected(ErrorCode.InvalidAccountId, () => bank.GetAccount(accountId));
        repository.DidNotReceive().FindById(Arg.Any<string>());
    }

    [Theory]
    [InlineData("99999999")]
    [InlineData("00000002")]
    public void UT04_3_GetUnknownAccount_IsRejected(string accountId)
    {
        GivenAccounts(Open("00000001"));

        AssertRejected(ErrorCode.AccountNotFound, () => bank.GetAccount(accountId));
    }
}
