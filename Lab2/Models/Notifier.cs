using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public sealed class Notifier
{
    private readonly INotifier _notification;

    private readonly HashSet<string> _susWords = new() { "adapter", "bridge", "composite", "proxy", "strategy", "template method" };

    public Notifier(INotifier notification)
    {
        _notification = notification;
    }

    public void NotifyMessage(Message message)
    {
        string content = $"{message.Title} {message.Body}";
        if (_susWords.Any(word => content.Contains(word, StringComparison.OrdinalIgnoreCase)))
        {
            _notification.Notify();
        }
    }
}