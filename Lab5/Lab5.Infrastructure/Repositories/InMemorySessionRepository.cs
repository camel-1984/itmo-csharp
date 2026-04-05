using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Repositories;

public sealed class InMemorySessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, Session> _sessions = new();

    public Session GetById(Guid sessionId)
    {
        return _sessions[sessionId];
    }

    public void Save(Session session)
    {
        _sessions[session.Id] = session;
    }

    public void Delete(Guid sessionId)
    {
        _sessions.Remove(sessionId);
    }

    public bool Exists(Guid sessionId)
    {
        return _sessions.ContainsKey(sessionId);
    }
}