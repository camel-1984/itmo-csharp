using Itmo.ObjectOrientedProgramming.Lab5.Core.Configuration;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;
using Microsoft.Extensions.Options;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Application.Services;

public class SessionService : ISessionService
{
    private readonly string _adminPassword;
    private readonly ISessionRepository _sessionRepository;
    private readonly IAccountRepository _accountRepository;

    public SessionService(
        ISessionRepository sessionRepository,
        IAccountRepository accountRepository,
        IOptions<AtmOptions> options)
    {
        _sessionRepository = sessionRepository;
        _accountRepository = accountRepository;
        _adminPassword = options.Value.AdminPassword;
    }

    public Guid CreateUserSession(string accountNumber, string pin)
    {
        if (!_accountRepository.Exists(accountNumber))
        {
            throw new ArgumentException("Account does not exists", nameof(accountNumber));
        }

        Account account = _accountRepository.GetByNumber(accountNumber);

        if (account.PinCode != pin)
        {
            throw new ArgumentException("Invalid PIN", nameof(pin));
        }

        var sessionId = Guid.NewGuid();
        var session = new Session.UserSession(sessionId, accountNumber);

        _sessionRepository.Save(session);
        return session.Id;
    }

    public Guid CreateAdminSession(string systemPassword)
    {
        if (systemPassword != _adminPassword)
        {
            throw new ArgumentException("Invalid system password", nameof(systemPassword));
        }

        var sessionId = Guid.NewGuid();
        var session = new Session.AdminSession(sessionId);

        _sessionRepository.Save(session);
        return session.Id;
    }

    public Session? GetSession(Guid sessionId)
    {
        return _sessionRepository.GetById(sessionId);
    }

    public bool ValidateSession(Guid sessionId)
    {
        return _sessionRepository.GetById(sessionId) is not null;
    }

    public void DeleteSession(Guid sessionId)
    {
        _sessionRepository.Delete(sessionId);
    }
}
