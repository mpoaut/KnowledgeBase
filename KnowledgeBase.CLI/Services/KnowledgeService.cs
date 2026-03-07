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

    public PagedResult<KnowledgeItem> SearchItems(
        string? keyword,
        IEnumerable<string>? tags,
        int pageNumber = 1,
        int pageSize = 5,
        TagFilterMode tagFilterMode = TagFilterMode.Any)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than 0.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than 0.");
        }

        var query = _items.AsEnumerable();

        var normalizedKeyword = keyword?.Trim();
        if (!string.IsNullOrWhiteSpace(normalizedKeyword))
        {
            query = query.Where(item =>
                item.Title.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase) ||
                item.Content.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase));
        }

        var normalizedTags = NormalizeTags(tags);
        if (normalizedTags.Count > 0)
        {
            query = tagFilterMode switch
            {
                TagFilterMode.All => query.Where(item =>
                    normalizedTags.All(filterTag =>
                        item.Tags.Any(itemTag => itemTag.Equals(filterTag, StringComparison.OrdinalIgnoreCase)))),
                _ => query.Where(item =>
                    item.Tags.Any(itemTag => normalizedTags.Contains(itemTag, StringComparer.OrdinalIgnoreCase)))
            };
        }

        var orderedItems = query
            .OrderByDescending(static item => item.CreatedAtUtc)
            .ToList();

        var totalCount = orderedItems.Count;
        var pagedItems = orderedItems
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<KnowledgeItem>
        {
            Items = pagedItems,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    private static List<string> NormalizeTags(IEnumerable<string>? tags)
    {
        if (tags is null)
        {
            return [];
        }

        return tags
            .Select(static tag => tag.Trim())
            .Where(static tag => !string.IsNullOrWhiteSpace(tag))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
