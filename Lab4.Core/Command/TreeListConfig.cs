namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class TreeListConfig
{
    public string FileIcon { get; set; } = "📝";

    public string DirectoryIcon { get; set; } = "📁";

    public string VerticalLine { get; set; } = "│   ";

    public string MiddleNode { get; set; } = "├── ";

    public string LastNode { get; set; } = "└── ";

    public string Indent { get; set; } = "    ";
}