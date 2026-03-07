using KnowledgeBase.CLI.Models;
using KnowledgeBase.CLI.Services;

namespace KnowledgeBase.CLI.Cli;

public sealed class ConsoleApp
{
    private readonly KnowledgeService _knowledgeService;

    public ConsoleApp(KnowledgeService knowledgeService)
    {
        _knowledgeService = knowledgeService;
    }

    public void Run()
    {
        while (true)
        {
            ShowMainMenu();
            var command = ReadMenuChoice();

            switch (command)
            {
                case "1":
                    AddItemFlow();
                    break;
                case "2":
                    ListItemsFlow();
                    break;
                case "3":
                    SearchItemsFlow();
                    break;
                case "0":
                    TryClear();
                    Console.WriteLine("Bye.");
                    return;
            }
        }
    }

    private void AddItemFlow()
    {
        TryClear();
        WriteHeader("Add Knowledge Item");

        Console.Write("Title: ");
        var title = Console.ReadLine() ?? string.Empty;

        Console.Write("Content: ");
        var content = Console.ReadLine() ?? string.Empty;

        Console.Write("Tags (comma separated): ");
        var tagsInput = Console.ReadLine() ?? string.Empty;
        var tags = tagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        try
        {
            var item = _knowledgeService.AddItem(title, content, tags);
            Console.WriteLine($"Added item: {item.Title} ({item.Id})");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Input error: {ex.Message}");
        }

        Pause();
    }

    private void ListItemsFlow()
    {
        TryClear();
        WriteHeader("Knowledge Item List");

        var items = _knowledgeService.GetAllItems();
        if (items.Count == 0)
        {
            Console.WriteLine("No knowledge items yet.");
            Pause();
            return;
        }

        Console.WriteLine($"Total items: {items.Count}");
        Console.WriteLine();
        for (var i = 0; i < items.Count; i++)
        {
            WriteItem(i + 1, items[i]);
        }

        Pause();
    }

    private void SearchItemsFlow()
    {
        TryClear();
        WriteHeader("Search / Filter");

        Console.Write("Keyword (title/content, optional): ");
        var keyword = Console.ReadLine();

        Console.Write("Tags (comma separated, optional): ");
        var tagsInput = Console.ReadLine() ?? string.Empty;
        var tags = ParseTags(tagsInput);

        var tagFilterMode = ReadTagFilterMode(tags);
        var pageSize = ReadPositiveInt("Page size (default 5): ", 5);

        var pageNumber = 1;
        while (true)
        {
            var result = _knowledgeService.SearchItems(keyword, tags, pageNumber, pageSize, tagFilterMode);

            TryClear();
            WriteHeader("Search Result");
            WriteSearchCriteria(keyword, tags, tagFilterMode);
            Console.WriteLine();

            if (result.TotalCount == 0)
            {
                Console.WriteLine("No matching knowledge items.");
                Pause();
                return;
            }

            var startIndex = (pageNumber - 1) * pageSize;
            for (var i = 0; i < result.Items.Count; i++)
            {
                WriteItem(startIndex + i + 1, result.Items[i]);
            }

            var totalPages = Math.Max(result.TotalPages, 1);
            Console.WriteLine();
            Console.WriteLine($"Page {result.PageNumber}/{totalPages} | Total matched: {result.TotalCount}");

            Console.Write("Command [N]ext [P]rev [Q]uit: ");
            var command = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
            switch (command)
            {
                case "N" when result.HasNextPage:
                    pageNumber++;
                    break;
                case "P" when result.HasPreviousPage:
                    pageNumber--;
                    break;
                case "Q":
                    return;
                default:
                    Console.WriteLine("No page change. Press Enter to continue...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private static void WriteItem(int index, KnowledgeItem item)
    {
        var tags = item.Tags.Count > 0 ? string.Join(", ", item.Tags) : "-";
        Console.WriteLine($"[{index}] {item.Title}");
        Console.WriteLine($"    Created(UTC): {item.CreatedAtUtc:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"    Tags: {tags}");
        Console.WriteLine($"    Content: {item.Content}");
    }

    private static void ShowMainMenu()
    {
        TryClear();
        WriteHeader("KnowledgeBase V2");
        Console.WriteLine("1. Add Knowledge Item");
        Console.WriteLine("2. List Knowledge Items");
        Console.WriteLine("3. Search / Filter");
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.Write("Select an option (0-3): ");
    }

    private static string ReadMenuChoice()
    {
        while (true)
        {
            var input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (input is "1" or "2" or "3" or "0")
            {
                return input;
            }

            Console.Write("Invalid option. Please enter 0, 1, 2, or 3: ");
        }
    }

    private static string[] ParseTags(string tagsInput)
    {
        return tagsInput
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    private static TagFilterMode ReadTagFilterMode(IReadOnlyCollection<string> tags)
    {
        if (tags.Count <= 1)
        {
            return TagFilterMode.Any;
        }

        Console.Write("Tag filter mode: 1=Any 2=All (default 1): ");
        var input = (Console.ReadLine() ?? string.Empty).Trim();
        return input == "2" ? TagFilterMode.All : TagFilterMode.Any;
    }

    private static int ReadPositiveInt(string prompt, int defaultValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = (Console.ReadLine() ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(input))
            {
                return defaultValue;
            }

            if (int.TryParse(input, out var value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a positive integer.");
        }
    }

    private static void WriteSearchCriteria(string? keyword, IReadOnlyCollection<string> tags, TagFilterMode mode)
    {
        var keywordLabel = string.IsNullOrWhiteSpace(keyword) ? "-" : keyword.Trim();
        var tagsLabel = tags.Count == 0 ? "-" : string.Join(", ", tags);
        Console.WriteLine($"Keyword: {keywordLabel}");
        Console.WriteLine($"Tags: {tagsLabel}");
        Console.WriteLine($"Tag Mode: {mode}");
    }

    private static void WriteHeader(string title)
    {
        Console.WriteLine("========================================");
        Console.WriteLine($" {title}");
        Console.WriteLine("========================================");
        Console.WriteLine();
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to return to menu...");
        Console.ReadLine();
    }

    private static void TryClear()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Ignore when no interactive terminal is attached.
        }
    }
}
