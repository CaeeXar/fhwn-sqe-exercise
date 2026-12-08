using BankSystem.Data;
using BankSystem.Logic;

namespace BankSystem.Tests.EndToEnd;

public class SessionTests
{
    private const string InvalidAccountId = "Error: Account ID must be 8 digits and not 00000000.";
    private const string InvalidAmount = "Error: Amount must be a number with \".\" and at most two decimals.";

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
}
