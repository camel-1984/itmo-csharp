using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class Program
{
    public static void Main()
    {
        SystemState systemState = new();
        FileSystemDictionary fileSystemDictionary = new();
        FileShowDictionary fileShowDictionary = new();
        ITreeListStrategy treeListStrategy = new TreeListConsoleStrategy();

        var parser = new Chain(systemState, fileSystemDictionary, fileShowDictionary, treeListStrategy);
        parser.CreateChain();

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) continue;

            try
            {
                var line = new Line();
                line.Parse(input);

                ICommand command = parser.ConnectParser.Parse(line);

                ResultCommand result = command.Execute();

                if (result is ResultCommand.FailureCommand)
                {
                    Console.WriteLine($"Error: {result.Problem}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
