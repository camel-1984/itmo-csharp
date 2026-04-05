using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public sealed class Topic
{
    public string Title { get; }

    private readonly List<IAddressee> _addresseeList = new();

    public Topic(string title)
    {
        Title = title;
    }

    public void AddAddressee(IAddressee addressee)
    {
        _addresseeList.Add(addressee);
    }

    public void RemoveAddressee(IAddressee addressee)
    {
        _addresseeList.Remove(addressee);
    }

    public void Receive(Message message)
    {
        foreach (IAddressee addressee in _addresseeList)
        {
            addressee.Receive(message);
        }
    }
}