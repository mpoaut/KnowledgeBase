namespace KnowledgeBase.CLI.Models;

public sealed class KnowledgeItem
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Title { get; init; }

    public required string Content { get; init; }

    public List<string> Tags { get; init; } = [];

    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}
