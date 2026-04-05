using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public interface IParser
{
    void SetNext(IParser parser);

    ICommand Parse(Line request);
}