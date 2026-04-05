namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;

public abstract class Session
{
    public Guid Id { get; init; }

    protected Session(Guid id)
    {
        Id = id;
    }

    public sealed class UserSession : Session
    {
        public string AccountNumber { get; init; }

        public UserSession(Guid id, string accountNumber) : base(id)
        {
            AccountNumber = accountNumber;
        }
    }

    public sealed class AdminSession : Session
    {
        public AdminSession(Guid id) : base(id)
        {
        }
    }
}
