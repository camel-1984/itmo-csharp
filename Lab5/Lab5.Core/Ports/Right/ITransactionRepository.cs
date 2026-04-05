using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;

public interface ITransactionRepository
{
    IReadOnlyCollection<Transaction> GetByAccountNumber(string accountNumber);

    void Save(Transaction transaction);
}
