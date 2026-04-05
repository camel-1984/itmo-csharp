using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees.Proxy;

public sealed class FilterProxy : AddresseeProxy
{
    private readonly IFilter _messageFilter;

    public FilterProxy(IAddressee addressee, IFilter messageFilter)
    : base(addressee)
    {
        _messageFilter = messageFilter;
    }

    public override void Receive(Message message)
    {
        if (_messageFilter.Filter(message))
        {
            base.Receive(message);
        }
    }
}