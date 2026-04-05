namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class TreeGotoCommand : ICommand
{
    private readonly string _path;

    private readonly SystemState _systemState;

    public TreeGotoCommand(string path, SystemState systemState)
    {
        _path = path;
        _systemState = systemState;
    }

    public ResultCommand Execute()
    {
        if (!_systemState.IsConnected)
        {
            return ResultCommand.Failure("is not connected");
        }

        string newPath;

        if (Path.IsPathRooted(_path))
        {
            newPath = _path;
        }
        else
        {
            newPath = Path.GetFullPath(Path.Combine(_systemState.LocalPath, _path));
        }

        if (!_systemState.IsValidDirectoryPath(newPath))
        {
            return ResultCommand.Failure("bad pathing");
        }

        _systemState.LocalPath = newPath;

        return ResultCommand.Success();
    }
}