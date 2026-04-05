namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

public sealed class Transaction
{
    public Guid TransactionID { get; init; }

    public string AccountNumber { get; init; }

    public decimal Amount { get; init; }

    public TransactionType Type { get; init; }

    public Transaction(Guid transactionID, string accountNumber, decimal amount, TransactionType type)
    {
        TransactionID = transactionID;
        AccountNumber = accountNumber;
        Amount = amount;
        Type = type;
    }
}