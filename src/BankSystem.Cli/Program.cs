using System.Diagnostics.CodeAnalysis;
using BankSystem.Data;
using BankSystem.Logic;

namespace BankSystem;

[ExcludeFromCodeCoverage]
internal static class Program
{
    private static void Main() => Cli.Run(new Bank(new InMemoryAccountRepository()), Console.In, Console.Out);
}
