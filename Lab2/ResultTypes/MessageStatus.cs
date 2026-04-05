namespace Itmo.ObjectOrientedProgramming.Lab2.ResultTypes;

public abstract record MessageStatus
{
    public static MessageStatus Read() => new ReadStatus();

    public static MessageStatus UnRead() => new UnReadStatus();

    public sealed record ReadStatus : MessageStatus;

    public sealed record UnReadStatus : MessageStatus;
}
