using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees.Proxy;

public abstract class AddresseeProxy : IAddressee
{
    private readonly IAddressee _addressee;

    protected AddresseeProxy(IAddressee addressee)
    {
        _addressee = addressee;
    }

    public virtual void Receive(Message message)
    {
        _addressee.Receive(message);
    }
}