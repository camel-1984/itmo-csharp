using Itmo.ObjectOrientedProgramming.Lab2.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public sealed class User
{
    private readonly List<UserMessage> _userMessages = new();

    public void Receive(Message message)
    {
        var receivedMessage = new UserMessage(message);
        _userMessages.Add(receivedMessage);
    }

    public void MarkAsRead(Message message)
    {
        UserMessage? userMessage = _userMessages.FirstOrDefault(
            m => m.Message.MessageId == message.MessageId);
        if (userMessage == null)
        {
            throw new ArgumentException("Message not found", nameof(message));
        }

        userMessage.MarkAsRead();
    }

    public MessageStatus CheckMessageStatus(Message message)
    {
        UserMessage? checkingMessage = _userMessages.FirstOrDefault(
            m => m.Message.MessageId == message.MessageId);
        if (checkingMessage == null)
        {
            throw new ArgumentException("Message not fount", nameof(message));
        }

        return checkingMessage.Status;
    }

    public int MessagesCount()
    {
        return _userMessages.Count;
    }
}