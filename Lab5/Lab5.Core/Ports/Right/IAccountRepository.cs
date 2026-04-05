using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Right;

public interface IAccountRepository
{
    Account GetByNumber(string accountNumber);

    void Save(Account account);

    bool Exists(string accountNumber);
}
