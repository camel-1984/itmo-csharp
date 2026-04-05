using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Repositories;

public sealed class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> _transactions = new();

    public IReadOnlyCollection<Transaction> GetByAccountNumber(string accountNumber)
    {
        return _transactions
            .Where(t => t.AccountNumber == accountNumber)
            .ToList()
            .AsReadOnly();
    }

    public void Save(Transaction transaction)
    {
        _transactions.Add(transaction);
    }
}
