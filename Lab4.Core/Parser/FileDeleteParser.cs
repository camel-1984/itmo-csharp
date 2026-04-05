using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class FileDeleteParser : BaseParser
{
    protected override string CommandName => "file";

    protected override string? SubCommandName => "delete";

    protected override int MinArgsCount => 2;

    private readonly SystemState _state;

    public FileDeleteParser(SystemState state)
    {
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        string path1 = line.Args[1];

        var command = new FileDeleteCommand(path1, _state);
        return command;
    }
}