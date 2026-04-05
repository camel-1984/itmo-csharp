using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class FileShowParser : BaseParser
{
    protected override string CommandName => "file";

    protected override string? SubCommandName => "show";

    protected override int MinArgsCount => 2;

    protected override int MinFlagsCount => 1;

    private readonly FileShowDictionary _fileShowDictionary;

    private readonly SystemState _state;

    public FileShowParser(SystemState state, FileShowDictionary fileShowDictionary)
    {
        _fileShowDictionary = fileShowDictionary;
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        string path = line.Args[1];
        string mode = line.Flags["m"];

        var command = new FileShowCommand(_state, mode, path, _fileShowDictionary);
        return command;
    }
}