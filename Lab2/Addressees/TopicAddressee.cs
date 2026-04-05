using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees;

public sealed class TopicAddressee : IAddressee
{
    private readonly Topic _topic;

    public TopicAddressee(Topic topic)
    {
        _topic = topic;
    }

    public void Receive(Message message)
    {
        _topic.Receive(message);
    }
}