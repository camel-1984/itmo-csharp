namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class LocalDirectory : IDirectory
{
    public LocalDirectory(string path)
    {
        Path = path;
    }

    public string Name => System.IO.Path.GetFileName(Path);

    public string Path { get; }

    public IEnumerable<IFileSystemNode> GetChildren()
    {
        List<IFileSystemNode> fileSystemNodes = new();

        foreach (string i in Directory.EnumerateFileSystemEntries(Path))
        {
            if (Directory.Exists(i))
                fileSystemNodes.Add(new LocalDirectory(i));
            else
                fileSystemNodes.Add(new LocalFile(i));
        }

        return fileSystemNodes;
    }
}
