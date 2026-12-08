using BankSystem.Data;
using BankSystem.Model;

namespace BankSystem.Tests.Unit;

public class InMemoryAccountRepositoryTests
{
    private readonly InMemoryAccountRepository repository = new();

    private static Account Open(string id) => new(id, "Anna Berger", 0m, 0m, false);

    [Fact]
    public void UT01_6_NewRepository_IsEmpty()
    {
        Assert.Empty(repository.FindAll());
        Assert.Null(repository.FindById("00000001"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void UT01_7_AddedAccounts_AreFoundAndListed(int count)
    {
        var accounts = Enumerable.Range(1, count).Select(i => Open(i.ToString("D8"))).ToList();

        accounts.ForEach(repository.Add);

        foreach (var account in accounts)
            Assert.Equal(account, repository.FindById(account.Id));
        Assert.Equivalent(accounts, repository.FindAll());
    }

    [Fact]
    public void UT01_8_Update_ReplacesAccountWithSameId()
    {
        repository.Add(Open("00000001"));
        var updated = new Account("00000001", "Anna Berger", 0m, 0m, true);

        repository.Update(updated);

        Assert.Equal(updated, repository.FindById("00000001"));
        Assert.Single(repository.FindAll());
    }

    [Fact]
    public void UT01_9_IdNotAdded_IsNotFound()
    {
        repository.Add(Open("00000001"));

        Assert.Null(repository.FindById("00000002"));
    }
}
