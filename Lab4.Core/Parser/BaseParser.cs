using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public abstract class BaseParser : IParser
{
    private IParser? _next;

    protected abstract string CommandName { get; }

    protected virtual string? SubCommandName => null;

    protected virtual int MinArgsCount { get; } = 0;

    protected virtual int MinFlagsCount { get; } = 0;

    public void SetNext(IParser parser)
    {
        _next = parser;
    }

    public ICommand Parse(Line request)
    {
        if (!CanHandle(request))
        {
            if (_next != null)
            {
                return _next.Parse(request);
            }

            throw new InvalidOperationException("Command not found or could not be handled.");
        }

        return Handle(request);
    }

    public bool CanHandle(Line line)
    {
        if (line.Command != CommandName)
        {
            return false;
        }

        if (line.Args.Count < MinArgsCount)
        {
            return false;
        }

        if (line.Flags.Count < MinFlagsCount)
        {
            return false;
        }

        if (line.Args.Count >= 2)
        {
            if (line.Args[0] != SubCommandName)
            {
                return false;
            }
        }

        return true;
    }

    public abstract ICommand Handle(Line line);
}