namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class DisconnectCommand : ICommand
{
    private readonly SystemState _systemState;

    public DisconnectCommand(SystemState systemState)
    {
        _systemState = systemState;
    }

    public ResultCommand Execute()
    {
        if (!_systemState.IsConnected)
        {
            return ResultCommand.Failure("not connected");
        }

        _systemState.Disconnect();

        return ResultCommand.Success();
    }
}
