using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public sealed class InMemoryArchiver : IArchiver
{
    private readonly List<Message> _messages = new();

    public void Archive(Message message)
    {
        _messages.Add(message);
    }
}