using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees.Proxy;

public sealed class LoggingProxy : AddresseeProxy
{
    private readonly ILogger _messageLogger;

    public LoggingProxy(IAddressee addressee, ILogger messageLogger) : base(addressee)
    {
        _messageLogger = messageLogger;
    }

    public override void Receive(Message message)
    {
        _messageLogger.Log(message);
        base.Receive(message);
    }
}