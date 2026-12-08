using System.Globalization;
using BankSystem.Logic;
using BankSystem.Model;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace BankSystem.Tests.Unit;

public class CliTests
{
    private static readonly string Usage = """
        Error: Unknown command or wrong number of arguments.
        Usage:
          open <customer name>
          open-balance <initial balance> <customer name>
          show <account id>
          close <account id>
          deposit <account id> <amount>
          withdraw <account id> <amount>
          limit <account id> <overdraft limit>
          customer-report <customer name>
          bank-report
          exit

        """.ReplaceLineEndings("\n");

    private static readonly Account Anna = new("00000001", "Anna Berger", 0m, 0m, false);
    private const string AnnaLine = "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open";

    private static readonly Report AnnaReport = new([Anna with { Balance = 1250.5m }, new("00000003", "Anna Berger", -30.50m, 50.00m, false)], 1220.00m);
    private const string AnnaReportLines = "00000001 | Anna Berger | 1250.50\n00000003 | Anna Berger | -30.50\nTotal: 1220.00\n";

    private readonly IBank bank = Substitute.For<IBank>();

    private string Run(params string[] lines)
    {
        var output = new StringWriter { NewLine = "\n" };
        Cli.Run(bank, new StringReader(string.Join("\n", lines)), output);
        return output.ToString();
    }

    public static TheoryData<string, Account, string> ShownAccounts => new()
    {
        { "show 00000001", Anna with { Balance = 1250.5m }, "00000001 | Anna Berger | balance 1250.50 | overdraft limit 0.00 | open" },
        { "show   00000001  ", Anna with { Balance = new decimal(0, 0, 0, true, 2) }, AnnaLine },
        { "show 00000001", new("00000001", "Ben Huber", -120.00m, 500.00m, false), "00000001 | Ben Huber | balance -120.00 | overdraft limit 500.00 | open" },
        { "show   00000001", Anna with { IsClosed = true }, "00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed" },
    };

    public static TheoryData<string, Report, string> CustomerReports => new()
    {
        { "customer-report Anna Berger", AnnaReport, AnnaReportLines },
        { "customer-report   Anna Berger  ", AnnaReport, AnnaReportLines },
        { "customer-report Anna Berger", new([], 0m), "Total: 0.00\n" },
    };

    [Theory]
    [InlineData("open Anna Berger")]
    [InlineData("open   Anna Berger  ")]
    public void UT01_10_Open_PassesTrimmedRestOfLineAsName(string line)
    {
        bank.OpenAccount("Anna Berger").Returns(Anna);

        Assert.Equal($"> {AnnaLine}\n> ", Run(line));
        bank.Received(1).OpenAccount("Anna Berger");
    }

    [Theory]
    [InlineData("open")]
    [InlineData("open   ")]
    [InlineData("open-balance 10.00")]
    [InlineData("open-balance   10.00  ")]
    [InlineData("customer-report")]
    [InlineData("customer-report   ")]
    public void UT01_11_MissingName_IsPassedAsEmpty(string line)
    {
        bank.OpenAccount(Arg.Any<string>()).Returns(Anna);
        bank.OpenAccount(Arg.Any<string>(), Arg.Any<string>()).Returns(Anna);
        bank.GetCustomerReport(Arg.Any<string>()).Returns(new Report([], 0m));

        Run(line);

        var call = Assert.Single(bank.ReceivedCalls());
        Assert.Equal("", call.GetArguments()[0]);
    }

    [Theory]
    [InlineData("transfer 1 2")]
    [InlineData("OPEN Anna Berger")]
    [InlineData("show")]
    [InlineData("show 00000001 x")]
    [InlineData("deposit 00000001")]
    [InlineData("open-balance")]
    [InlineData("bank-report x")]
    [InlineData("exit now")]
    public void UT01_12_UnknownCommandOrWrongArguments_PrintsUsage(string line)
    {
        Assert.Equal($"> {Usage}> ", Run(line));
        Assert.Empty(bank.ReceivedCalls());
    }

    [Fact]
    public void UT01_13_Prompt_IsWrittenBeforeEachLine()
    {
        bank.GetAccount("00000001").Returns(Anna);
        var output = new StringWriter();
        var outputWhenRead = new List<string>();
        var input = Substitute.For<TextReader>();
        input.ReadLine().Returns(
            _ => { outputWhenRead.Add(output.ToString()); return "show 00000001"; },
            _ => { outputWhenRead.Add(output.ToString()); return null; });

        Cli.Run(bank, input, output);

        Assert.Equal("> ", outputWhenRead[0]);
        Assert.Equal($"> {AnnaLine}{output.NewLine}> ", outputWhenRead[1]);
    }

    [Fact]
    public void UT01_14_EmptyLines_AreIgnored()
    {
        Assert.Equal("> > > ", Run("", "   "));
        Assert.Empty(bank.ReceivedCalls());
    }

    [Fact]
    public void UT01_15_Exit_EndsSession()
    {
        Assert.Equal("> ", Run("exit", "bank-report"));
        Assert.Empty(bank.ReceivedCalls());
    }

    [Fact]
    public void UT01_16_EndOfInput_EndsSession()
    {
        bank.GetAccount("00000001").Returns(Anna);

        Assert.Equal($"> {AnnaLine}\n> ", Run("show 00000001"));
    }

    [Fact]
    public void UT01_17_BankException_PrintsErrorAndSessionContinues()
    {
        bank.GetAccount("00000002").Throws(new BankException(ErrorCode.AccountNotFound, "Account 00000002 does not exist."));
        bank.GetAccount("00000001").Returns(Anna);

        Assert.Equal($"> Error: Account 00000002 does not exist.\n> {AnnaLine}\n> ", Run("show 00000002", "show 00000001"));
    }

    [Theory]
    [InlineData("open-balance 150.75 Anna Berger")]
    [InlineData("open-balance   150.75   Anna Berger  ")]
    public void UT02_6_OpenBalance_PassesAmountAndName(string line)
    {
        bank.OpenAccount("Anna Berger", "150.75").Returns(Anna with { Balance = 150.75m });

        Assert.Equal("> 00000001 | Anna Berger | balance 150.75 | overdraft limit 0.00 | open\n> ", Run(line));
        bank.Received(1).OpenAccount("Anna Berger", "150.75");
    }

    [Theory]
    [InlineData("close 00000001")]
    [InlineData("close   00000001  ")]
    public void UT03_6_Close_CallsCloseAccount(string line)
    {
        bank.CloseAccount("00000001").Returns(Anna with { IsClosed = true });

        Assert.Equal("> 00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | closed\n> ", Run(line));
        bank.Received(1).CloseAccount("00000001");
    }

    [Theory]
    [MemberData(nameof(ShownAccounts))]
    public void UT04_4_Show_PrintsAccountLine(string line, Account account, string expected)
    {
        bank.GetAccount("00000001").Returns(account);

        Assert.Equal($"> {expected}\n> ", Run(line));
        bank.Received(1).GetAccount("00000001");
    }

    [Fact]
    public void UT04_5_Amounts_ArePrintedWithPointUnderGermanCulture()
    {
        bank.GetAccount("00000001").Returns(Anna with { Balance = 1250.5m, OverdraftLimit = 500m });
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            Assert.Equal("> 00000001 | Anna Berger | balance 1250.50 | overdraft limit 500.00 | open\n> ", Run("show 00000001"));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Theory]
    [InlineData("deposit 00000001 10.00")]
    [InlineData("deposit   00000001  10.00  ")]
    public void UT05_8_Deposit_CallsDepositWithIdAndAmount(string line)
    {
        bank.Deposit("00000001", "10.00").Returns(Anna with { Balance = 10.00m });

        Assert.Equal("> 00000001 | Anna Berger | balance 10.00 | overdraft limit 0.00 | open\n> ", Run(line));
        bank.Received(1).Deposit("00000001", "10.00");
    }

    [Theory]
    [InlineData("withdraw 00000001 10.00")]
    [InlineData("withdraw   00000001  10.00  ")]
    public void UT06_10_Withdraw_CallsWithdrawWithIdAndAmount(string line)
    {
        bank.Withdraw("00000001", "10.00").Returns(Anna with { Balance = -10.00m, OverdraftLimit = 50.00m });

        Assert.Equal("> 00000001 | Anna Berger | balance -10.00 | overdraft limit 50.00 | open\n> ", Run(line));
        bank.Received(1).Withdraw("00000001", "10.00");
    }

    [Theory]
    [InlineData("limit 00000001 500.00")]
    [InlineData("limit   00000001  500.00  ")]
    public void UT07_8_Limit_CallsSetOverdraftLimitWithIdAndLimit(string line)
    {
        bank.SetOverdraftLimit("00000001", "500.00").Returns(Anna with { OverdraftLimit = 500.00m });

        Assert.Equal("> 00000001 | Anna Berger | balance 0.00 | overdraft limit 500.00 | open\n> ", Run(line));
        bank.Received(1).SetOverdraftLimit("00000001", "500.00");
    }

    [Theory]
    [MemberData(nameof(CustomerReports))]
    public void UT08_6_CustomerReport_PrintsAccountLinesAndTotal(string line, Report report, string expected)
    {
        bank.GetCustomerReport("Anna Berger").Returns(report);

        Assert.Equal($"> {expected}> ", Run(line));
        bank.Received(1).GetCustomerReport("Anna Berger");
    }

    [Fact]
    public void UT09_3_BankReport_PrintsAccountLinesAndTotal()
    {
        bank.GetBankReport().Returns(new Report([Anna with { Balance = 100.00m }, new("00000002", "Ben Huber", -120.5m, 500.00m, false)], -20.50m));

        Assert.Equal("> 00000001 | Anna Berger | 100.00\n00000002 | Ben Huber | -120.50\nTotal: -20.50\n> ", Run("bank-report"));
        bank.Received(1).GetBankReport();
    }
}
