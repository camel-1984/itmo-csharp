using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Filters;

public sealed class ImportanceFilter : IFilter
{
    private readonly MessageImportance _importanceLevel;

    public ImportanceFilter(MessageImportance importanceLevel)
    {
        _importanceLevel = importanceLevel;
    }

    public bool Filter(Message message)
    {
        return message.ImportanceLevel >= _importanceLevel;
    }
}