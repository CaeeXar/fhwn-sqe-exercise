using BankSystem.Data;
using BankSystem.Logic;

namespace BankSystem.Tests.EndToEnd;

public class SessionTests
{
    private const string InvalidAccountId = "Error: Account ID must be 8 digits and not 00000000.";
    private const string InvalidAmount = "Error: Amount must be a number with \".\" and at most two decimals.";
    private const string NotPositiveAmount = "Error: Amount must be greater than 0.00.";
    private const string AnnaBergerReport = "00000001 | Anna Berger | 100.00\n00000003 | Anna Berger | -30.50\nTotal: 69.50";

    // Given part of AC-08.1 and AC-09.1, which differ only in the customer of the closed account 00000004.
    private static string[] ReportAccounts(string closedAccountCustomer) =>
    [
        "open-balance 100.00 Anna Berger",
        "open-balance 50.00 Ben Huber",
        "open Anna Berger",
        "limit 00000003 30.50",
        "withdraw 00000003 30.50",
        $"open {closedAccountCustomer}",
        "close 00000004",
    ];

    // Runs the commands and "exit" in a new bank; returns the output of each command.
    private static string[] Session(params string[] commands)
    {
        var output = new StringWriter { NewLine = "\n" };
        Cli.Run(new Bank(new InMemoryAccountRepository()), new StringReader(string.Join("\n", [.. commands, "exit"])), output);
        return [.. output.ToString().Split("> ")[1..^1].Select(response => response.TrimEnd('\n'))];
    }

    [Fact]
    public void E2E01_1_Open_GivesFirstAccountWithTrimmedName()
    {
        Assert.Equal(
            ["00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open"],
            Session("open   Anna Berger  "));
    }

    [Fact]
    public void E2E01_2_Open_GetsIdAfterClosedAccount()
    {
        var output = Session("open Anna Berger", "open Anna Berger", "close 00000002", "open Ben Huber");

        Assert.Equal("00000003 | Ben Huber | balance 0.00 | overdraft limit 0.00 | open", output[^1]);
    }

    [Fact]
    public void E2E01_3_OpenForExistingCustomerInOtherCase_KeepsName()
    {
        var output = Session("open Anna Berger", "open ANNA BERGER");

        Assert.Equal("00000002 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open", output[^1]);
    }

    [Fact]
    public void E2E01_4_OpenForCustomerWithClosedAccount_KeepsName()
    {
        var output = Session("open Anna Berger", "close 00000001", "open anna berger");

        Assert.Equal("00000002 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open", output[^1]);
    }

    [Fact]
    public void E2E01_5_OpenWithEmptyName_OpensNoAccount()
    {
        Assert.Equal(
            ["Error: Customer name must not be empty.", "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open"],
            Session("open    ", "open Anna Berger"));
    }

    [Fact]
    public void E2E02_1_OpenBalance_GivesAccountWithBalance()
    {
        Assert.Equal(
            ["00000001 | Anna Berger | balance 150.75 | overdraft limit 0.00 | open"],
            Session("open-balance 150.75 Anna Berger"));
    }

    [Fact]
    public void E2E02_2_OpenBalanceWithInvalidAmount_OpensNoAccount()
    {
        Assert.Equal(
            [
                "Error: Amount must not be negative.",
                InvalidAmount,
                InvalidAmount,
                InvalidAmount,
                "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open",
            ],
            Session(
                "open-balance -0.01 Anna Berger",
                "open-balance 10.555 Anna Berger",
                "open-balance 10,50 Anna Berger",
                "open-balance ten Anna Berger",
                "open Anna Berger"));
    }

    [Fact]
    public void E2E02_3_OpenBalanceWithEmptyName_OpensNoAccount()
    {
        Assert.Equal(
            ["Error: Customer name must not be empty.", "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open"],
            Session("open-balance 150.75    ", "open Anna Berger"));
    }

    [Fact]
    public void E2E03_1_Close_ShowsAccountClosed()
    {
        var output = Session("open Anna Berger", "close 00000001", "show 00000001");

        Assert.Equal(
            ["00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed", "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed"],
            output[^2..]);
    }

    [Theory]
    [InlineData(new[] { "open-balance 25.00 Anna Berger" }, "25.00", "0.00")]
    [InlineData(new[] { "open Anna Berger", "limit 00000001 10.00", "withdraw 00000001 10.00" }, "-10.00", "10.00")]
    public void E2E03_2_CloseWithBalance_KeepsAccountOpen(string[] given, string balance, string limit)
    {
        var output = Session([.. given, "close 00000001", "show 00000001"]);

        Assert.Equal(
            [$"Error: Account 00000001 cannot be closed with balance {balance}.", $"00000001 | Anna Berger | balance {balance} | overdraft limit {limit} | open"],
            output[^2..]);
    }

    [Fact]
    public void E2E03_3_CloseClosedAccount_KeepsItClosed()
    {
        var output = Session("open Anna Berger", "close 00000001", "close 00000001", "show 00000001");

        Assert.Equal(
            ["Error: Account 00000001 is closed.", "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed"],
            output[^2..]);
    }

    [Fact]
    public void E2E03_4_CloseInvalidOrUnknownId_KeepsAccountOpen()
    {
        var output = Session("open Anna Berger", "close 1234567", "close 00000000", "close 1234567a", "close 00000002", "show 00000001");

        Assert.Equal(
            [
                InvalidAccountId,
                InvalidAccountId,
                InvalidAccountId,
                "Error: Account 00000002 does not exist.",
                "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open",
            ],
            output[1..]);
    }

    [Fact]
    public void E2E04_1_Show_DisplaysOpenAccount()
    {
        var output = Session("open-balance 1250.50 Anna Berger", "show 00000001");

        Assert.Equal("00000001 | Anna Berger | balance 1250.50 | overdraft limit 0.00 | open", output[^1]);
    }

    [Fact]
    public void E2E04_2_Show_DisplaysNegativeBalanceAndLimit()
    {
        var output = Session("open Ben Huber", "limit 00000001 500.00", "withdraw 00000001 120.00", "show 00000001");

        Assert.Equal("00000001 | Ben Huber | balance -120.00 | overdraft limit 500.00 | open", output[^1]);
    }

    [Fact]
    public void E2E04_3_Show_DisplaysClosedAccount()
    {
        var output = Session("open Anna Berger", "close 00000001", "show 00000001");

        Assert.Equal("00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed", output[^1]);
    }

    [Fact]
    public void E2E04_4_ShowInvalidOrUnknownId_DisplaysError()
    {
        var output = Session("open Anna Berger", "show 1234567", "show 00000000", "show 1234567a", "show 00000002");

        Assert.Equal([InvalidAccountId, InvalidAccountId, InvalidAccountId, "Error: Account 00000002 does not exist."], output[1..]);
    }

    [Fact]
    public void E2E05_1_Deposit_IncreasesBalance()
    {
        var output = Session("open-balance 100.00 Anna Berger", "deposit 00000001 50.25");

        Assert.Equal("00000001 | Anna Berger | balance 150.25 | overdraft limit 0.00 | open", output[^1]);
    }

    [Fact]
    public void E2E05_2_DepositOfCents_IsExact()
    {
        var output = Session("open-balance 0.10 Anna Berger", "deposit 00000001 0.20");

        Assert.Equal("00000001 | Anna Berger | balance 0.30 | overdraft limit 0.00 | open", output[^1]);
    }

    [Fact]
    public void E2E05_3_DepositInvalidAmount_KeepsBalance()
    {
        var output = Session(
            "open-balance 100.00 Anna Berger",
            "deposit 00000001 0.00",
            "deposit 00000001 -5.00",
            "deposit 00000001 10.555",
            "deposit 00000001 10,50",
            "deposit 00000001 ten",
            "show 00000001");

        Assert.Equal(
            [
                NotPositiveAmount,
                NotPositiveAmount,
                InvalidAmount,
                InvalidAmount,
                InvalidAmount,
                "00000001 | Anna Berger | balance 100.00 | overdraft limit 0.00 | open",
            ],
            output[1..]);
    }

    [Fact]
    public void E2E05_4_DepositOnClosedAccount_KeepsItClosed()
    {
        var output = Session("open Anna Berger", "close 00000001", "deposit 00000001 10.00", "show 00000001");

        Assert.Equal(
            ["Error: Account 00000001 is closed.", "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed"],
            output[^2..]);
    }

    [Fact]
    public void E2E05_5_DepositInvalidOrUnknownId_KeepsBalance()
    {
        var output = Session(
            "open-balance 100.00 Anna Berger",
            "deposit 1234567 10.00",
            "deposit 00000000 10.00",
            "deposit 1234567a 10.00",
            "deposit 00000002 10.00",
            "show 00000001");

        Assert.Equal(
            [
                InvalidAccountId,
                InvalidAccountId,
                InvalidAccountId,
                "Error: Account 00000002 does not exist.",
                "00000001 | Anna Berger | balance 100.00 | overdraft limit 0.00 | open",
            ],
            output[1..]);
    }

    [Fact]
    public void E2E06_1_Withdraw_DecreasesBalance()
    {
        var output = Session("open-balance 100.00 Anna Berger", "withdraw 00000001 40.50");

        Assert.Equal("00000001 | Anna Berger | balance 59.50 | overdraft limit 0.00 | open", output[^1]);
    }

    [Fact]
    public void E2E06_2_WithdrawWithinLimit_GivesNegativeBalance()
    {
        var output = Session("open-balance 100.00 Anna Berger", "limit 00000001 200.00", "withdraw 00000001 300.00");

        Assert.Equal("00000001 | Anna Berger | balance -200.00 | overdraft limit 200.00 | open", output[^1]);
    }

    [Theory]
    [InlineData(new[] { "open-balance 100.00 Anna Berger" }, "100.01", "0.00")]
    [InlineData(new[] { "open-balance 100.00 Anna Berger", "limit 00000001 200.00" }, "300.01", "200.00")]
    public void E2E06_3_WithdrawBeyondLimit_KeepsBalance(string[] given, string amount, string limit)
    {
        var output = Session([.. given, $"withdraw 00000001 {amount}", "show 00000001"]);

        Assert.Equal(
            [
                $"Error: Withdrawal exceeds the overdraft limit of account 00000001: balance 100.00, overdraft limit {limit}.",
                $"00000001 | Anna Berger | balance 100.00 | overdraft limit {limit} | open",
            ],
            output[^2..]);
    }

    [Fact]
    public void E2E06_4_WithdrawInvalidAmount_KeepsBalance()
    {
        var output = Session(
            "open-balance 100.00 Anna Berger",
            "withdraw 00000001 0.00",
            "withdraw 00000001 -5.00",
            "withdraw 00000001 10.555",
            "withdraw 00000001 10,50",
            "withdraw 00000001 ten",
            "show 00000001");

        Assert.Equal(
            [
                NotPositiveAmount,
                NotPositiveAmount,
                InvalidAmount,
                InvalidAmount,
                InvalidAmount,
                "00000001 | Anna Berger | balance 100.00 | overdraft limit 0.00 | open",
            ],
            output[1..]);
    }

    [Fact]
    public void E2E06_5_WithdrawFromClosedAccount_KeepsItClosed()
    {
        var output = Session("open Anna Berger", "close 00000001", "withdraw 00000001 10.00", "show 00000001");

        Assert.Equal(
            ["Error: Account 00000001 is closed.", "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed"],
            output[^2..]);
    }

    [Fact]
    public void E2E06_6_WithdrawInvalidOrUnknownId_KeepsBalance()
    {
        var output = Session(
            "open-balance 100.00 Anna Berger",
            "withdraw 1234567 10.00",
            "withdraw 00000000 10.00",
            "withdraw 1234567a 10.00",
            "withdraw 00000002 10.00",
            "show 00000001");

        Assert.Equal(
            [
                InvalidAccountId,
                InvalidAccountId,
                InvalidAccountId,
                "Error: Account 00000002 does not exist.",
                "00000001 | Anna Berger | balance 100.00 | overdraft limit 0.00 | open",
            ],
            output[1..]);
    }

    [Fact]
    public void E2E07_1_Limit_IsSet()
    {
        var output = Session("open-balance 100.00 Anna Berger", "limit 00000001 500.00");

        Assert.Equal("00000001 | Anna Berger | balance 100.00 | overdraft limit 500.00 | open", output[^1]);
    }

    [Fact]
    public void E2E07_2_Limit_ReplacesPreviousLimit()
    {
        var output = Session("open-balance 100.00 Anna Berger", "limit 00000001 500.00", "limit 00000001 200.00");

        Assert.Equal("00000001 | Anna Berger | balance 100.00 | overdraft limit 200.00 | open", output[^1]);
    }

    [Fact]
    public void E2E07_3_LimitBelowBalance_KeepsLimit()
    {
        var output = Session(
            "open-balance 100.00 Anna Berger",
            "limit 00000001 500.00",
            "withdraw 00000001 400.00",
            "limit 00000001 299.99",
            "show 00000001");

        Assert.Equal(
            [
                "Error: Overdraft limit 299.99 does not cover balance -300.00 of account 00000001.",
                "00000001 | Anna Berger | balance -300.00 | overdraft limit 500.00 | open",
            ],
            output[^2..]);
    }

    [Fact]
    public void E2E07_4_InvalidLimit_KeepsLimit()
    {
        var output = Session(
            "open Anna Berger",
            "limit 00000001 500.00",
            "limit 00000001 -0.01",
            "limit 00000001 10.555",
            "limit 00000001 10,50",
            "limit 00000001 ten",
            "show 00000001");

        Assert.Equal(
            [
                "Error: Amount must not be negative.",
                InvalidAmount,
                InvalidAmount,
                InvalidAmount,
                "00000001 | Anna Berger | balance 0.00 | overdraft limit 500.00 | open",
            ],
            output[2..]);
    }

    [Fact]
    public void E2E07_5_LimitOnClosedAccount_KeepsNoLimit()
    {
        var output = Session("open Anna Berger", "close 00000001", "limit 00000001 500.00", "show 00000001");

        Assert.Equal(
            ["Error: Account 00000001 is closed.", "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed"],
            output[^2..]);
    }

    [Fact]
    public void E2E07_6_LimitInvalidOrUnknownId_KeepsNoLimit()
    {
        var output = Session(
            "open Anna Berger",
            "limit 1234567 500.00",
            "limit 00000000 500.00",
            "limit 1234567a 500.00",
            "limit 00000002 500.00",
            "show 00000001");

        Assert.Equal(
            [
                InvalidAccountId,
                InvalidAccountId,
                InvalidAccountId,
                "Error: Account 00000002 does not exist.",
                "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open",
            ],
            output[1..]);
    }

    [Fact]
    public void E2E08_1_CustomerReport_ListsOpenAccountsWithTotal()
    {
        var output = Session([.. ReportAccounts("Anna Berger"), "customer-report Anna Berger"]);

        Assert.Equal(AnnaBergerReport, output[^1]);
    }

    [Fact]
    public void E2E08_2_CustomerReportInOtherCaseWithSpaces_GivesSameReport()
    {
        var output = Session([.. ReportAccounts("Anna Berger"), "customer-report   anna berger  "]);

        Assert.Equal(AnnaBergerReport, output[^1]);
    }

    [Fact]
    public void E2E08_3_CustomerReportWithOnlyClosedAccount_ListsNoAccount()
    {
        var output = Session("open Anna Berger", "close 00000001", "customer-report Anna Berger");

        Assert.Equal("Total: 0.00", output[^1]);
    }

    [Fact]
    public void E2E08_4_CustomerReportForUnknownCustomer_DisplaysError()
    {
        var output = Session("open Anna Berger", "customer-report Clara Novak");

        Assert.Equal("Error: No account was opened for customer Clara Novak.", output[^1]);
    }

    [Fact]
    public void E2E09_1_BankReport_ListsOpenAccountsWithTotal()
    {
        var output = Session([.. ReportAccounts("Ben Huber"), "bank-report"]);

        Assert.Equal(
            "00000001 | Anna Berger | 100.00\n00000002 | Ben Huber | 50.00\n00000003 | Anna Berger | -30.50\nTotal: 119.50",
            output[^1]);
    }

    [Fact]
    public void E2E09_2_BankReportOfCents_IsExact()
    {
        var output = Session("open-balance 0.10 Anna Berger", "open-balance 0.20 Ben Huber", "bank-report");

        Assert.Equal("00000001 | Anna Berger | 0.10\n00000002 | Ben Huber | 0.20\nTotal: 0.30", output[^1]);
    }

    [Fact]
    public void E2E09_3_BankReportOfEmptyBank_ListsNoAccount()
    {
        Assert.Equal(["Total: 0.00"], Session("bank-report"));
    }
}
