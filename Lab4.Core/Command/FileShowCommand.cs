using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class FileShowCommand : ICommand
{
    private readonly SystemState _systemState;

    private readonly string _mode;

    private readonly string _path;

    private readonly FileShowDictionary _dictionary;

    public FileShowCommand(SystemState systemState, string mode, string path, FileShowDictionary dictionary)
    {
        _systemState = systemState;
        _mode = mode;
        _path = path;
        _dictionary = dictionary;
    }

    public ResultCommand Execute()
    {
        if (!_systemState.IsConnected)
        {
            throw new InvalidOperationException("is not connected");
        }

        string filePath = _path;

        if (!Path.IsPathRooted(_path))
        {
            filePath = Path.GetFullPath(Path.Combine(_systemState.LocalPath, filePath));
        }

        if (!_systemState.IsValidFilePath(filePath))
        {
            return ResultCommand.Failure("bad pathing");
        }

        IFile file = _systemState.FileSystem.GetFile(filePath);
        string content = file.ReadContent();

        if (!_dictionary.Dictionary.TryGetValue(_mode, out IFileShowStrategy? strat))
        {
            return ResultCommand.Failure("bad pathing");
        }

        strat.Execute(content);

        return ResultCommand.Success();
    }
}