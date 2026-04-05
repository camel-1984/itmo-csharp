using Itmo.ObjectOrientedProgramming.Lab2.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public sealed class Message
{
    public string Title { get; init; }

    public string Body { get; init; }

    public MessageImportance ImportanceLevel { get; init; }

    public Guid MessageId { get; } = Guid.NewGuid();

    public Message(string title, string body, MessageImportance importanceLevel)
    {
        Title = string.IsNullOrWhiteSpace(title)
            ? throw new ArgumentException("Title cannot be null or empty", nameof(title))
            : title;

        Body = string.IsNullOrWhiteSpace(body)
            ? throw new ArgumentException("Body cannot be null or empty", nameof(body))
            : body;

        ImportanceLevel = importanceLevel ?? throw new ArgumentNullException(nameof(importanceLevel));
    }
}