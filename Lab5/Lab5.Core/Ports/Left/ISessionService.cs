using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;

public interface ISessionService
{
    Guid CreateUserSession(string accountNumber, string pin);

    Guid CreateAdminSession(string systemPassword);

    Session? GetSession(Guid sessionId);

    bool ValidateSession(Guid sessionId);

    void DeleteSession(Guid sessionId);
}
