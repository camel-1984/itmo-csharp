namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class LocalFileSystem : IFileSystem
{
    public IDirectory GetDirectory(string path)
    {
        return new LocalDirectory(path);
    }

    public IFile GetFile(string path)
    {
        return new LocalFile(path);
    }

    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    public bool FileExists(string path)
    {
        return File.Exists(path);
    }

    public void MoveFile(string sourcePath, string destinationPath)
    {
        File.Move(sourcePath, destinationPath);
    }

    public void CopyFile(string sourcePath, string destinationPath)
    {
        File.Copy(sourcePath, destinationPath);
    }

    public void DeleteFile(string path)
    {
        File.Delete(path);
    }

    public void RenameFile(string path, string newName)
    {
        string? directory = Path.GetDirectoryName(path);
        string newPath = Path.Combine(directory ?? string.Empty, newName);
        File.Move(path, newPath);
    }
}