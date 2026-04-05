using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class FileCopyParser : BaseParser
{
    protected override string CommandName => "file";

    protected override string? SubCommandName => "copy";

    protected override int MinArgsCount => 3;

    private readonly SystemState _state;

    public FileCopyParser(SystemState state)
    {
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        string path1 = line.Args[1];
        string path2 = line.Args[2];

        var command = new FileCopyCommand(path1, path2, _state);
        return command;
    }
}