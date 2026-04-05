namespace Itmo.ObjectOrientedProgramming.Lab2.ResultTypes;

public abstract record MessageImportance
{
    public abstract int Level { get; }

    public static MessageImportance Low() => new LowImportance();

    public static MessageImportance Middle() => new MiddleImportance();

    public static MessageImportance High() => new HighImportance();

    public static bool operator <=(MessageImportance left, MessageImportance right)
        => left.Level <= right.Level;

    public static bool operator >=(MessageImportance left, MessageImportance right)
        => left.Level >= right.Level;

    public sealed record LowImportance : MessageImportance
    {
        public override int Level => 1;
    }

    public sealed record MiddleImportance : MessageImportance
    {
        public override int Level => 2;
    }

    public sealed record HighImportance : MessageImportance
    {
        public override int Level => 3;
    }
}
