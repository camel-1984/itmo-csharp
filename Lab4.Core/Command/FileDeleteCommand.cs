namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class FileDeleteCommand : ICommand
{
    private readonly string _sourcePath;

    private readonly SystemState _systemState;

    public FileDeleteCommand(string sourcePath, SystemState systemState)
    {
        _sourcePath = sourcePath;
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

        _systemState.FileSystem.DeleteFile(path);

        return ResultCommand.Success();
    }
}