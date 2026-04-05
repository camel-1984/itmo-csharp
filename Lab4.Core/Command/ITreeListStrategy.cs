namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

public interface ITreeListStrategy
{
    void Execute(int maxDepth, SystemState systemState);
}