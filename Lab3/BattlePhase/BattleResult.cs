namespace Itmo.ObjectOrientedProgramming.Lab3.BattlePhase;

public abstract record BattleResult
{
    public static BattleResult FirstWin() => new FirstWinner();

    public static BattleResult SecondWin() => new SecondWinner();

    public static BattleResult Draw() => new NoWinner();

    public sealed record FirstWinner : BattleResult;

    public sealed record SecondWinner : BattleResult;

    public sealed record NoWinner : BattleResult;
}