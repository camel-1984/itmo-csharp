using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;

public interface IAccountService
{
    Account CreateAccount(Guid sessionId, string accountNumber, string pin);

    decimal GetBalance(Guid sessionId);

    void Withdraw(Guid sessionId, decimal amount);

    void Deposit(Guid sessionId, decimal amount);
}
