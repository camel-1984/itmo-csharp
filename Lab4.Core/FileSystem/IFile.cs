namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IFile : IFileSystemNode
{
    string ReadContent();
}