namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IDirectory : IFileSystemNode
{
    IEnumerable<IFileSystemNode> GetChildren();
}