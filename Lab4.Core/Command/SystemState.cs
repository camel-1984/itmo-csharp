using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class SystemState
{
    private IFileSystem? _fileSystem;
    private string? _connectionPath;
    private string? _localPath;

    public bool IsConnected => _fileSystem is not null;

    public IFileSystem FileSystem => _fileSystem
        ?? throw new InvalidOperationException("Not connected");

    public string ConnectionPath => _connectionPath
        ?? throw new InvalidOperationException("Not connected");

    public string LocalPath
    {
        get => _localPath ?? throw new InvalidOperationException("Not connected");
        set => _localPath = value;
    }

    public void Connect(IFileSystem fileSystem, string connectionPath)
    {
        if (IsConnected)
            throw new InvalidOperationException("Already connected");

        _fileSystem = fileSystem;
        _connectionPath = connectionPath;
        _localPath = connectionPath;
    }

    public void Disconnect()
    {
        if (!IsConnected)
            throw new InvalidOperationException("Not connected");

        _fileSystem = null;
        _connectionPath = null;
        _localPath = null;
    }

    public bool IsValidPath(string path)
    {
        string[] connectionPathSplit = ConnectionPath.Split('/');
        string[] pathSplit = path.Split('/');

        if (pathSplit.Length < connectionPathSplit.Length)
        {
            return false;
        }

        for (int i = 0; i < connectionPathSplit.Length; i++)
        {
            if (connectionPathSplit[i] != pathSplit[i])
            {
                return false;
            }
        }

        return true;
    }

    public bool IsValidDirectoryPath(string path)
    {
        if (IsValidPath(path))
        {
            if (!FileSystem.DirectoryExists(path))
            {
                return false;
            }

            return true;
        }

        return false;
    }

    public bool IsValidFilePath(string path)
    {
        if (IsValidPath(path))
        {
            if (!FileSystem.FileExists(path))
            {
                return false;
            }

            return true;
        }

        return false;
    }
}