using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class TreeGoToParser : BaseParser
{
    private readonly SystemState _state;

    protected override string CommandName => "tree";

    protected override string? SubCommandName => "goto";

    protected override int MinArgsCount => 2;

    public TreeGoToParser(SystemState state)
    {
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        string path = line.Args[1];

        var command = new TreeGotoCommand(path, _state);
        return command;
    }
}