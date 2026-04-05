namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class FileRenameCommand : ICommand
{
    private readonly string _sourcePath;

    private readonly string _name;

    private readonly SystemState _systemState;

    public FileRenameCommand(string sourcePath, string name, SystemState systemState)
    {
        _sourcePath = sourcePath;
        _name = name;
        _systemState = systemState;
    }

    public ResultCommand Execute()
    {
        string path = _sourcePath;

        if (!Path.IsPathRooted(path))
        {
            path = Path.GetFullPath(Path.Combine(_systemState.LocalPath, path));
        }

        if (!_systemState.IsValidFilePath(path))
        {
            return ResultCommand.Failure("bad pathing");
        }

        _systemState.FileSystem.RenameFile(path, _name);

        return ResultCommand.Success();
    }
}