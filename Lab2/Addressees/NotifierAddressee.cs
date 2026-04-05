using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees;

public sealed class NotifierAddressee : IAddressee
{
    private readonly Notifier _notification;

    public NotifierAddressee(Notifier notification)
    {
        _notification = notification;
    }

    public void Receive(Message message)
    {
        _notification.NotifyMessage(message);
    }
}