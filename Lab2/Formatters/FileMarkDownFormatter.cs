namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public sealed class FileMarkDownFormatter : MarkdownFormatter
{
    private readonly string _filePath;

    public FileMarkDownFormatter(string filePath)
    {
        _filePath = filePath;
    }

    public override void CompleteMessage()
    {
        string formattedMessage = GetFormattedMessage();
        File.WriteAllText(_filePath, formattedMessage);
        ClearBuilder();
    }
}