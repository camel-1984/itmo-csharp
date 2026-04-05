using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class DisconnectParser : BaseParser
{
    private readonly SystemState _state;

    protected override string CommandName => "disconnect";

    public DisconnectParser(SystemState state)
    {
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        var command = new DisconnectCommand(_state);
        return command;
    }
}