using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class FileRenameParser : BaseParser
{
    protected override string CommandName => "file";

    protected override string? SubCommandName => "rename";

    protected override int MinArgsCount => 3;

    private readonly SystemState _state;

    public FileRenameParser(SystemState state)
    {
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        string path1 = line.Args[1];
        string name = line.Args[2];

        var command = new FileRenameCommand(path1, name, _state);
        return command;
    }
}