using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Application.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ISessionRepository _sessionRepository;

    public AccountService(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        ISessionRepository sessionRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _sessionRepository = sessionRepository;
    }

    public Account CreateAccount(Guid sessionId, string accountNumber, string pin)
    {
        if (!_sessionRepository.Exists(sessionId))
        {
            throw new InvalidOperationException("Invalid session");
        }

        Session? session = _sessionRepository.GetById(sessionId);

        if (session is not Session.AdminSession)
        {
            throw new InvalidOperationException("Only admin can create accounts");
        }

        if (_accountRepository.Exists(accountNumber))
        {
            throw new InvalidOperationException("Account already exists");
        }

        var account = new Account(accountNumber, pin, initialBalance: 0);
        _accountRepository.Save(account);
        return account;
    }

    public decimal GetBalance(Guid sessionId)
    {
        if (!_sessionRepository.Exists(sessionId))
        {
            throw new InvalidOperationException("Invalid session");
        }

        Session? session = _sessionRepository.GetById(sessionId);

        if (session is not Session.UserSession userSession)
        {
            throw new InvalidOperationException("Only user session can view balance");
        }

        string accountNumber = userSession.AccountNumber;

        if (!_accountRepository.Exists(accountNumber))
        {
            throw new InvalidOperationException("Account does not exists");
        }

        Account account = _accountRepository.GetByNumber(accountNumber);

        return account.Balance;
    }

    public void Withdraw(Guid sessionId, decimal amount)
    {
        if (!_sessionRepository.Exists(sessionId))
        {
            throw new InvalidOperationException("Invalid session");
        }

        Session? session = _sessionRepository.GetById(sessionId);

        if (session is not Session.UserSession userSession)
        {
            throw new InvalidOperationException("Only user session can withdraw");
        }

        string accountNumber = userSession.AccountNumber;

        if (!_accountRepository.Exists(accountNumber))
        {
            throw new InvalidOperationException("Account does not exists");
        }

        Account account = _accountRepository.GetByNumber(accountNumber);

        account.Withdraw(amount);

        _accountRepository.Save(account);

        var transaction = new Transaction(
            Guid.NewGuid(),
            accountNumber,
            amount,
            TransactionType.CreateWithdrawal());

        _transactionRepository.Save(transaction);
    }

    public void Deposit(Guid sessionId, decimal amount)
    {
        if (!_sessionRepository.Exists(sessionId))
        {
            throw new InvalidOperationException("Invalid session");
        }

        Session? session = _sessionRepository.GetById(sessionId);

        if (session is not Session.UserSession userSession)
        {
            throw new InvalidOperationException("Only user session can deposit");
        }

        string accountNumber = userSession.AccountNumber;

        if (!_accountRepository.Exists(accountNumber))
        {
            throw new InvalidOperationException("Account does not exists");
        }

        Account account = _accountRepository.GetByNumber(accountNumber);

        account.Deposit(amount);

        _accountRepository.Save(account);

        var transaction = new Transaction(
            Guid.NewGuid(),
            accountNumber,
            amount,
            TransactionType.CreateDeposit());

        _transactionRepository.Save(transaction);
    }
}
