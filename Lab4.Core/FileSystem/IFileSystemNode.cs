namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IFileSystemNode
{
    string Name { get; }

    string Path { get; }
}