namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class LocalFile : IFile
{
    public LocalFile(string path)
    {
        Path = path;
    }

    public string Name => System.IO.Path.GetFileName(Path);

    public string Path { get; }

    public string ReadContent()
    {
        return File.ReadAllText(Path);
    }
}