namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class FileShowDictionary
{
    public Dictionary<string, IFileShowStrategy> Dictionary { get; } = new();

    public FileShowDictionary()
    {
        Dictionary.Add("console", new FileShowConsoleStrategy());
    }
}