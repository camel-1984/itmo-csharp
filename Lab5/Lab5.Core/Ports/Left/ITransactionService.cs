using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;

public interface ITransactionService
{
    IReadOnlyCollection<Transaction> GetTransactionHistory(Guid sessionId);
}
