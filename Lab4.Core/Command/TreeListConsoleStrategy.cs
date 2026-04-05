using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class TreeListConsoleStrategy : ITreeListStrategy
{
    private readonly TreeListConfig _config;

    public TreeListConsoleStrategy()
    {
        _config = new TreeListConfig();
    }

    public void Execute(int maxDepth, SystemState systemState)
    {
        string startDirPath = systemState.LocalPath;
        IDirectory startDir = systemState.FileSystem.GetDirectory(startDirPath);

        Console.WriteLine($"{_config.DirectoryIcon} {startDir.Name}");
        BuildTree(startDir, string.Empty, true, maxDepth, 0);
    }

    private void BuildTree(IFileSystemNode node, string indent, bool isLast, int maxDepth, int currentDepth)
    {
        if (currentDepth >= maxDepth) return;

        if (currentDepth > 0)
        {
            Console.Write(indent);
            Console.Write(isLast ? _config.LastNode : _config.MiddleNode);

            string icon = node is IDirectory ? _config.DirectoryIcon : _config.FileIcon;
            Console.WriteLine($"{icon} {node.Name}");
        }

        if (node is IDirectory directory)
        {
            IFileSystemNode[] children = directory.GetChildren().ToArray();
            string newIndent = indent + (isLast ? _config.Indent : _config.VerticalLine);

            for (int i = 0; i < children.Length; i++)
            {
                BuildTree(children[i], newIndent, i == children.Length - 1, maxDepth, currentDepth + 1);
            }
        }
    }
}
