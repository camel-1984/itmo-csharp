namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public sealed class ConsoleMarkDownFormatter : MarkdownFormatter
{
    public override void CompleteMessage()
    {
        string formattedMessage = GetFormattedMessage();
        Console.WriteLine(formattedMessage);
        ClearBuilder();
    }
}