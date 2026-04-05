namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class LocalFileSystemCreator : IFileSystemCreator
{
    public IFileSystem CreateFileSystem()
    {
        return new LocalFileSystem();
    }
}