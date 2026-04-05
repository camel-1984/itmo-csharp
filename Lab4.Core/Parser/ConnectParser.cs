using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class ConnectParser : BaseParser
{
    private readonly FileSystemDictionary _fileSystemDictionary;

    private readonly SystemState _state;

    protected override string CommandName => "connect";

    protected override int MinArgsCount => 1;

    public ConnectParser(FileSystemDictionary fileSystemDictionary, SystemState state)
    {
        _fileSystemDictionary = fileSystemDictionary;
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        string path = line.Args[0];
        string mode = "local";

        if (line.Flags.ContainsKey("m"))
        {
            mode = line.Flags["m"];
        }

        var command = new ConnectCommand(path, _state, _fileSystemDictionary, mode);
        return command;
    }
}