using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class ConnectCommand : ICommand
{
    private readonly string _path;
    private readonly string _mode;
    private readonly SystemState _state;
    private readonly FileSystemDictionary _dictionary;

    public ConnectCommand(string path, SystemState state, FileSystemDictionary dictionary, string mode = "local")
    {
        if (!Path.IsPathRooted(path))
        {
            throw new ArgumentException("not absolute path aaaa", nameof(path));
        }

        _path = path;
        _mode = mode;
        _dictionary = dictionary;
        _state = state;
    }

    public ResultCommand Execute()
    {
        if (!_dictionary.Dictionary.TryGetValue(_mode, out IFileSystemCreator? fileSystemCreator))
        {
            return ResultCommand.Failure("no such file system");
        }

        IFileSystem fileSystem = fileSystemCreator.CreateFileSystem();

        _state.Connect(fileSystem, _path);

        return ResultCommand.Success();
    }
}