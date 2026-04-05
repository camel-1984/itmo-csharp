using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ISessionRepository _sessionRepository;

    public TransactionService(
        ITransactionRepository transactionRepository,
        ISessionRepository sessionRepository)
    {
        _transactionRepository = transactionRepository;
        _sessionRepository = sessionRepository;
    }

    public IReadOnlyCollection<Transaction> GetTransactionHistory(Guid sessionId)
    {
        if (!_sessionRepository.Exists(sessionId))
        {
            throw new UnauthorizedAccessException("Invalid session");
        }

        Session? session = _sessionRepository.GetById(sessionId);

        if (session is not Session.UserSession userSession)
        {
            throw new UnauthorizedAccessException("Only user session can view transaction history");
        }

        string accountNumber = userSession.AccountNumber;
        return _transactionRepository.GetByAccountNumber(accountNumber);
    }
}
