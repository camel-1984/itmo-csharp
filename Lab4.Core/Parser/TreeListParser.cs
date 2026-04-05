using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class TreeListParser : BaseParser
{
    protected override string CommandName => "tree";

    protected override string? SubCommandName => "list";

    protected override int MinArgsCount => 1;

    protected override int MinFlagsCount => 1;

    private readonly ITreeListStrategy _treeListStrategy;

    private readonly SystemState _state;

    public TreeListParser(SystemState state, ITreeListStrategy treeListStrategy)
    {
        _treeListStrategy = treeListStrategy;
        _state = state;
    }

    public override ICommand Handle(Line line)
    {
        string depthStr = line.Flags["d"];

        if (int.TryParse(depthStr, out int num))
        {
            var command = new TreeListCommand(_state, num, _treeListStrategy);
            return command;
        }

        throw new ArgumentException("bad number");
    }
}