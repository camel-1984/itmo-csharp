namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class FileShowConsoleStrategy : IFileShowStrategy
{
    public void Execute(string content)
    {
        Console.WriteLine(content);
    }
}