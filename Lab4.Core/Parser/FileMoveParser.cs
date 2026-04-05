using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class FileMoveParser : BaseParser
{
    protected override string CommandName => "file";

    protected override string? SubCommandName => "move";

    protected override int MinArgsCount => 3;

    private readonly SystemState _state;

    public FileMoveParser(SystemState state)
    {
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        string path1 = line.Args[1];
        string path2 = line.Args[2];

        var command = new FileMoveCommand(path1, path2, _state);
        return command;
    }
}