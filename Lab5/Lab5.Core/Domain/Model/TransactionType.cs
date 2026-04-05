namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

public abstract class TransactionType
{
    public static TransactionType CreateDeposit() => new Deposit();

    public static TransactionType CreateWithdrawal() => new Withdrawal();

    public sealed class Deposit : TransactionType;

    public sealed class Withdrawal : TransactionType;
}