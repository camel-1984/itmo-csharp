using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public abstract class MarkdownFormatter : IFormatter
{
    private readonly StringBuilder _builder = new();

    public virtual void FormatTitle(string title)
    {
        _builder.Append($"# {title}");
        _builder.AppendLine();
    }

    public virtual void FormatBody(string body)
    {
        _builder.Append($"{body}");
        _builder.AppendLine();
    }

    public abstract void CompleteMessage();

    protected string GetFormattedMessage()
    {
        return _builder.ToString();
    }

    protected void ClearBuilder()
    {
        _builder.Clear();
    }
}