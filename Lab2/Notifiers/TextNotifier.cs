using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Notifiers;

public sealed class TextNotifier : INotifier
{
    private readonly Message _message;

    public TextNotifier(Message message)
    {
        _message = message;
    }

    public void Notify()
    {
        Console.WriteLine(_message.Title);
        Console.WriteLine(_message.Body);
    }
}