using Itmo.ObjectOrientedProgramming.Lab2.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public sealed class UserMessage
{
    public Message Message { get; }

    public MessageStatus Status { get; private set; }

    public UserMessage(Message message)
    {
        Message = message;
        Status = MessageStatus.UnRead();
    }

    public void MarkAsRead()
    {
        if (Status == MessageStatus.Read())
        {
            throw new InvalidOperationException("Message is already read");
        }

        Status = MessageStatus.Read();
    }
}