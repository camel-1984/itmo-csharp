using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Repositories;

public sealed class InMemoryAccountRepository : IAccountRepository
{
    private readonly Dictionary<string, Account> _dictionary = new();

    public Account GetByNumber(string accountNumber)
    {
        return _dictionary[accountNumber];
    }

    public void Save(Account account)
    {
        _dictionary[account.AccountNumber] = account;
    }

    public bool Exists(string accountNumber)
    {
        return _dictionary.ContainsKey(accountNumber);
    }
}