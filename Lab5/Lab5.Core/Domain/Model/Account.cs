namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

public sealed class Account
{
    public string AccountNumber { get; init; }

    public string PinCode { get; init; }

    public decimal Balance { get; private set; }

    public Account(string accountNumber, string pinCode, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        PinCode = pinCode;
        Balance = initialBalance;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive", nameof(amount));
        }

        if (Balance < amount)
        {
            throw new InvalidOperationException($"Insufficient balance. Current: {Balance}, Required: {amount}");
        }

        Balance -= amount;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive", nameof(amount));
        }

        Balance += amount;
    }
}