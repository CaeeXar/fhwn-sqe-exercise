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

    private static Account Open(string id, string name = "Anna Berger", decimal balance = 0m, decimal limit = 0m) =>
        new(id, name, balance, limit, false);

    private static Account Closed(string id, string name = "Anna Berger") => new(id, name, 0m, 0m, true);

    private void AssertReport(Report report, Account[] accounts, decimal total)
    {
        Assert.Equal(accounts, report.Accounts);
        Assert.Equal(total, report.Total);
        repository.Received(1).FindAll();
        repository.DidNotReceive().Add(Arg.Any<Account>());
        repository.DidNotReceive().Update(Arg.Any<Account>());
    }

    // Accounts of AC-08.1, stored in any order.
    private static readonly Account[] ReportAccounts =
    [
        Open("00000003", balance: -30.50m),
        Open("00000002", "Ben Huber", 50.00m),
        Closed("00000004"),
        Open("00000001", balance: 100.00m),
    ];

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

    public static TheoryData<string> InvalidAccountIds => new()
    {
        "00000000", "1234567", "123456789", "1234567a", "-1234567", " 1234567", "", "１２３４５６７８",
    };

    public static TheoryData<string, string> UnknownAccountIds => new()
    {
        { "99999999", "10.00" },
        { "00000002", "10.00" },
        { "00000002", "ten" },
    };

    public static TheoryData<string> InvalidAmounts => new()
    {
        "10.555", "10,50", "1,000.00", "ten", "", "+10.00", " 10.00", "1 000", "10.", ".50", "１０.５０",
        "79228162514264337593543950336", "-79228162514264337593543950336",
    };

    public static TheoryData<string> NotPositiveAmounts => new() { "0.00", "-0.00", "-0.01", "-5.00" };

    public static TheoryData<decimal, string, decimal> Deposits => new()
    {
        { 100.00m, "0.01", 100.01m },
        { 100.00m, "10", 110.00m },
        { 100.00m, "10.5", 110.50m },
        { 100.00m, "50.25", 150.25m },
        { 0.10m, "0.20", 0.30m },
        { -120.00m, "50.25", -69.75m },
    };

    public static TheoryData<string, decimal> WithdrawalsWithinBalance => new()
    {
        { "0.01", 99.99m },
        { "40", 60.00m },
        { "40.5", 59.50m },
        { "100.00", 0.00m },
    };

    public static TheoryData<decimal, string, decimal> WithdrawalsWithinLimit => new()
    {
        { 100.00m, "100.01", -0.01m },
        { 100.00m, "300.00", -200.00m },
        { -150.00m, "50.00", -200.00m },
    };

    public static TheoryData<decimal, string> WithdrawalsBeyondLimit => new()
    {
        { 100.00m, "300.01" },
        { -200.00m, "0.01" },
    };

    public static TheoryData<decimal, decimal, string, decimal> CoveringLimits => new()
    {
        { 100.00m, 0.00m, "500.00", 500.00m },
        { 100.00m, 0.00m, "500", 500.00m },
        { 100.00m, 500.00m, "200.00", 200.00m },
        { 100.00m, 500.00m, "200.5", 200.50m },
        { 100.00m, 500.00m, "0.00", 0.00m },
        { 100.00m, 500.00m, "-0.00", 0.00m },
        { 100.00m, 0.00m, "0.01", 0.01m },
        { -300.00m, 500.00m, "300.00", 300.00m },
        { -300.00m, 500.00m, "300.01", 300.01m },
    };

    public static TheoryData<Account[], Account[], decimal> CustomerReports => new()
    {
        { ReportAccounts, [Open("00000001", balance: 100.00m), Open("00000003", balance: -30.50m)], 69.50m },
        { [Open("00000002", "Ben Huber", 50.00m), Open("00000001", balance: 25.00m)], [Open("00000001", balance: 25.00m)], 25.00m },
    };

    public static TheoryData<Account[]> BanksWithoutClaraNovak => new() { Array.Empty<Account>(), ReportAccounts };

    public static TheoryData<Account[], Account[], decimal> BankReports => new()
    {
        {
            ReportAccounts,
            [Open("00000001", balance: 100.00m), Open("00000002", "Ben Huber", 50.00m), Open("00000003", balance: -30.50m)],
            119.50m
        },
        {
            [Open("00000002", "Ben Huber", 0.20m), Open("00000001", balance: 0.10m)],
            [Open("00000001", balance: 0.10m), Open("00000002", "Ben Huber", 0.20m)],
            0.30m
        },
        {
            [Open("00000002", "Ben Huber", -20.50m), Open("00000001", balance: -10.00m)],
            [Open("00000001", balance: -10.00m), Open("00000002", "Ben Huber", -20.50m)],
            -30.50m
        },
    };

    public static TheoryData<Account[]> BanksWithoutOpenAccounts => new()
    {
        Array.Empty<Account>(),
        new[] { Closed("00000001"), Closed("00000002", "Ben Huber") },
    };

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

    [Theory]
    [MemberData(nameof(Deposits))]
    public void UT05_1_PositiveDeposit_IsAdded(decimal balance, string amount, decimal expected)
    {
        GivenAccounts(Open("00000001", balance: balance));

        var account = bank.Deposit("00000001", amount);

        Assert.Equal(Open("00000001", balance: expected), account);
        repository.Received(1).Update(account);
    }

    [Theory]
    [MemberData(nameof(NotPositiveAmounts))]
    public void UT05_2_DepositNotPositive_IsRejected(string amount)
    {
        GivenAccounts(Open("00000001", balance: 100.00m));

        AssertRejected(ErrorCode.AmountNotPositive, () => bank.Deposit("00000001", amount));
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public void UT05_3_InvalidDepositAmount_IsRejected(string amount)
    {
        GivenAccounts(Open("00000001", balance: 100.00m));

        AssertRejected(ErrorCode.InvalidAmount, () => bank.Deposit("00000001", amount));
    }

    [Fact]
    public void UT05_4_DepositUnderGermanCulture_IsParsedWithPoint()
    {
        GivenAccounts(Open("00000001", balance: 100.00m));
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            Assert.Equal(110.50m, bank.Deposit("00000001", "10.50").Balance);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Theory]
    [InlineData("10.00")]
    [InlineData("ten")]
    public void UT05_5_DepositOnClosedAccount_IsRejected(string amount)
    {
        GivenAccounts(Closed("00000001"));

        AssertRejected(ErrorCode.AccountClosed, () => bank.Deposit("00000001", amount));
    }

    [Theory]
    [MemberData(nameof(InvalidAccountIds))]
    public void UT05_6_DepositInvalidAccountId_IsRejected(string accountId)
    {
        AssertRejected(ErrorCode.InvalidAccountId, () => bank.Deposit(accountId, "10.00"));
        repository.DidNotReceive().FindById(Arg.Any<string>());
    }

    [Theory]
    [MemberData(nameof(UnknownAccountIds))]
    public void UT05_7_DepositUnknownAccount_IsRejected(string accountId, string amount)
    {
        GivenAccounts(Open("00000001", balance: 100.00m));

        AssertRejected(ErrorCode.AccountNotFound, () => bank.Deposit(accountId, amount));
    }

    [Theory]
    [MemberData(nameof(WithdrawalsWithinBalance))]
    public void UT06_1_WithdrawalWithinBalance_IsSubtracted(string amount, decimal expected)
    {
        GivenAccounts(Open("00000001", balance: 100.00m));

        var account = bank.Withdraw("00000001", amount);

        Assert.Equal(Open("00000001", balance: expected), account);
        repository.Received(1).Update(account);
    }

    [Fact]
    public void UT06_2_WithdrawalBeyondBalanceWithoutLimit_IsRejected()
    {
        GivenAccounts(Open("00000001", balance: 100.00m));

        AssertRejected(ErrorCode.OverdraftLimitExceeded, () => bank.Withdraw("00000001", "100.01"));
    }

    [Theory]
    [MemberData(nameof(WithdrawalsWithinLimit))]
    public void UT06_3_WithdrawalWithinLimit_IsSubtracted(decimal balance, string amount, decimal expected)
    {
        GivenAccounts(Open("00000001", balance: balance, limit: 200.00m));

        var account = bank.Withdraw("00000001", amount);

        Assert.Equal(Open("00000001", balance: expected, limit: 200.00m), account);
        repository.Received(1).Update(account);
    }

    [Theory]
    [MemberData(nameof(WithdrawalsBeyondLimit))]
    public void UT06_4_WithdrawalBeyondLimit_IsRejected(decimal balance, string amount)
    {
        GivenAccounts(Open("00000001", balance: balance, limit: 200.00m));

        AssertRejected(ErrorCode.OverdraftLimitExceeded, () => bank.Withdraw("00000001", amount));
    }

    [Theory]
    [MemberData(nameof(NotPositiveAmounts))]
    public void UT06_5_WithdrawalNotPositive_IsRejected(string amount)
    {
        GivenAccounts(Open("00000001", balance: 100.00m));

        AssertRejected(ErrorCode.AmountNotPositive, () => bank.Withdraw("00000001", amount));
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public void UT06_6_InvalidWithdrawalAmount_IsRejected(string amount)
    {
        GivenAccounts(Open("00000001", balance: 100.00m));

        AssertRejected(ErrorCode.InvalidAmount, () => bank.Withdraw("00000001", amount));
    }

    [Theory]
    [InlineData("10.00")]
    [InlineData("ten")]
    public void UT06_7_WithdrawalFromClosedAccount_IsRejected(string amount)
    {
        GivenAccounts(Closed("00000001"));

        AssertRejected(ErrorCode.AccountClosed, () => bank.Withdraw("00000001", amount));
    }

    [Theory]
    [MemberData(nameof(InvalidAccountIds))]
    public void UT06_8_WithdrawalInvalidAccountId_IsRejected(string accountId)
    {
        AssertRejected(ErrorCode.InvalidAccountId, () => bank.Withdraw(accountId, "10.00"));
        repository.DidNotReceive().FindById(Arg.Any<string>());
    }

    [Theory]
    [MemberData(nameof(UnknownAccountIds))]
    public void UT06_9_WithdrawalUnknownAccount_IsRejected(string accountId, string amount)
    {
        GivenAccounts(Open("00000001", balance: 100.00m));

        AssertRejected(ErrorCode.AccountNotFound, () => bank.Withdraw(accountId, amount));
    }

    [Theory]
    [MemberData(nameof(CoveringLimits))]
    public void UT07_1_LimitCoveringBalance_ReplacesPreviousLimit(decimal balance, decimal oldLimit, string limit, decimal expected)
    {
        GivenAccounts(Open("00000001", balance: balance, limit: oldLimit));

        var account = bank.SetOverdraftLimit("00000001", limit);

        Assert.Equal(Open("00000001", balance: balance, limit: expected), account);
        repository.Received(1).Update(account);
    }

    [Theory]
    [InlineData("299.99")]
    [InlineData("0.00")]
    public void UT07_2_LimitBelowBalance_IsRejected(string limit)
    {
        GivenAccounts(Open("00000001", balance: -300.00m, limit: 500.00m));

        AssertRejected(ErrorCode.LimitBelowBalance, () => bank.SetOverdraftLimit("00000001", limit));
    }

    [Theory]
    [InlineData("-0.01")]
    [InlineData("-500.00")]
    public void UT07_3_NegativeLimit_IsRejected(string limit)
    {
        GivenAccounts(Open("00000001", balance: 100.00m, limit: 500.00m));

        AssertRejected(ErrorCode.NegativeAmount, () => bank.SetOverdraftLimit("00000001", limit));
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public void UT07_4_InvalidLimit_IsRejected(string limit)
    {
        GivenAccounts(Open("00000001", balance: 100.00m, limit: 500.00m));

        AssertRejected(ErrorCode.InvalidAmount, () => bank.SetOverdraftLimit("00000001", limit));
    }

    [Theory]
    [InlineData("500.00")]
    [InlineData("ten")]
    public void UT07_5_LimitOnClosedAccount_IsRejected(string limit)
    {
        GivenAccounts(Closed("00000001"));

        AssertRejected(ErrorCode.AccountClosed, () => bank.SetOverdraftLimit("00000001", limit));
    }

    [Theory]
    [MemberData(nameof(InvalidAccountIds))]
    public void UT07_6_LimitInvalidAccountId_IsRejected(string accountId)
    {
        AssertRejected(ErrorCode.InvalidAccountId, () => bank.SetOverdraftLimit(accountId, "500.00"));
        repository.DidNotReceive().FindById(Arg.Any<string>());
    }

    [Theory]
    [MemberData(nameof(UnknownAccountIds))]
    public void UT07_7_LimitUnknownAccount_IsRejected(string accountId, string limit)
    {
        GivenAccounts(Open("00000001"));

        AssertRejected(ErrorCode.AccountNotFound, () => bank.SetOverdraftLimit(accountId, limit));
    }

    [Theory]
    [MemberData(nameof(CustomerReports))]
    public void UT08_1_CustomerReport_ListsOpenAccountsByIdWithTotal(Account[] stored, Account[] listed, decimal total)
    {
        GivenAccounts(stored);

        AssertReport(bank.GetCustomerReport("Anna Berger"), listed, total);
    }

    [Theory]
    [InlineData("  anna berger  ")]
    [InlineData("ANNA BERGER")]
    public void UT08_2_CustomerReport_MatchesNameIgnoringCaseAndSpaces(string name)
    {
        GivenAccounts(ReportAccounts);

        AssertReport(bank.GetCustomerReport(name), [Open("00000001", balance: 100.00m), Open("00000003", balance: -30.50m)], 69.50m);
    }

    [Fact]
    public void UT08_3_CustomerWithOnlyClosedAccounts_GetsEmptyReport()
    {
        GivenAccounts(Closed("00000001"), Open("00000002", "Ben Huber", 50.00m));

        AssertReport(bank.GetCustomerReport("Anna Berger"), [], 0m);
    }

    [Theory]
    [MemberData(nameof(BanksWithoutClaraNovak))]
    public void UT08_4_CustomerReportForUnknownName_IsRejected(Account[] stored)
    {
        GivenAccounts(stored);

        AssertRejected(ErrorCode.UnknownCustomer, () => bank.GetCustomerReport("Clara Novak"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UT08_5_CustomerReportWithEmptyName_IsRejected(string name)
    {
        AssertRejected(ErrorCode.EmptyCustomerName, () => bank.GetCustomerReport(name));
        repository.DidNotReceive().FindAll();
    }

    [Theory]
    [MemberData(nameof(BankReports))]
    public void UT09_1_BankReport_ListsOpenAccountsByIdWithTotal(Account[] stored, Account[] listed, decimal total)
    {
        GivenAccounts(stored);

        AssertReport(bank.GetBankReport(), listed, total);
    }

    [Theory]
    [MemberData(nameof(BanksWithoutOpenAccounts))]
    public void UT09_2_BankWithoutOpenAccounts_GetsEmptyReport(Account[] stored)
    {
        GivenAccounts(stored);

        AssertReport(bank.GetBankReport(), [], 0m);
    }
}
