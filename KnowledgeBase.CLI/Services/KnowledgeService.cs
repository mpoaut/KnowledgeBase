using KnowledgeBase.CLI.Models;

namespace KnowledgeBase.CLI.Services;

public sealed class KnowledgeService
{
    private readonly List<KnowledgeItem> _items = [];

    public KnowledgeService(IEnumerable<KnowledgeItem>? seedItems = null)
    {
        if (seedItems is null)
        {
            return;
        }

        _items.AddRange(seedItems);
    }

    public KnowledgeItem AddItem(string title, string content, IEnumerable<string> tags)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Content is required.", nameof(content));
        }

        var normalizedTags = tags
            .Select(static tag => tag.Trim())
            .Where(static tag => !string.IsNullOrWhiteSpace(tag))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var item = new KnowledgeItem
        {
            Title = title.Trim(),
            Content = content.Trim(),
            Tags = normalizedTags
        };

        _items.Add(item);
        return item;
    }

    public IReadOnlyList<KnowledgeItem> GetAllItems()
    {
        return _items
            .OrderByDescending(static item => item.CreatedAtUtc)
            .ToList();
    }
}
