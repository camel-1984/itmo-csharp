using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;

public interface ISessionRepository
{
    Session GetById(Guid sessionId);

    void Save(Session session);

    void Delete(Guid sessionId);

    bool Exists(Guid sessionId);
}
