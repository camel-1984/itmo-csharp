namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public abstract class ResultCommand
{
    public abstract string? Problem { get; }

    public static ResultCommand Success() => new SuccessCommand();

    public static ResultCommand Failure(string error) => new FailureCommand(error);

    public sealed class SuccessCommand : ResultCommand
    {
        public override string? Problem => null;
    }

    public sealed class FailureCommand : ResultCommand
    {
        private readonly string _problem;

        public FailureCommand(string error)
        {
            _problem = error;
        }

        public override string Problem => _problem;
    }
}
