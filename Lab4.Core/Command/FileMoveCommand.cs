namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class FileMoveCommand : ICommand
{
    private readonly string _sourcePath;

    private readonly string _destinationPath;

    private readonly SystemState _systemState;

    public FileMoveCommand(string sourcePath, string destinationPath, SystemState systemState)
    {
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
        _systemState = systemState;
    }

    public ResultCommand Execute()
    {
        string firstPath = _sourcePath;

        if (!Path.IsPathRooted(firstPath))
        {
            firstPath = Path.GetFullPath(Path.Combine(_systemState.LocalPath, firstPath));
        }

        if (!_systemState.IsValidFilePath(firstPath))
        {
            return ResultCommand.Failure("bad pathing");
        }

        string secondPath = _destinationPath;

        if (!Path.IsPathRooted(secondPath))
        {
            secondPath = Path.GetFullPath(Path.Combine(_systemState.LocalPath, secondPath));
        }

        if (!_systemState.IsValidPath(secondPath))
        {
            return ResultCommand.Failure("bad pathing");
        }

        _systemState.FileSystem.MoveFile(firstPath, secondPath);

        return ResultCommand.Success();
    }
}