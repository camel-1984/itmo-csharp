namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public class TreeListCommand : ICommand
{
    private readonly SystemState _systemState;
    private readonly int _depth;
    private readonly ITreeListStrategy _treeListStrategy;

    public TreeListCommand(SystemState systemState, int depth, ITreeListStrategy strategy)
    {
        _systemState = systemState;
        _depth = depth;
        _treeListStrategy = strategy;
    }

    public ResultCommand Execute()
    {
        _treeListStrategy.Execute(_depth, _systemState);

        return ResultCommand.Success();
    }
}
