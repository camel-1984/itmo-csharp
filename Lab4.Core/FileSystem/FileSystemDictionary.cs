namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class FileSystemDictionary
{
    public Dictionary<string, IFileSystemCreator> Dictionary { get; } = new();

    public FileSystemDictionary()
    {
        Dictionary.Add("local", new LocalFileSystemCreator());
    }
}