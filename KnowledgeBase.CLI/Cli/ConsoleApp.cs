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
        WriteHeader("KnowledgeBase V1");
        Console.WriteLine("1. Add Knowledge Item");
        Console.WriteLine("2. List Knowledge Items");
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.Write("Select an option (0-2): ");
    }

    private static string ReadMenuChoice()
    {
        while (true)
        {
            var input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (input is "1" or "2" or "0")
            {
                return input;
            }

            Console.Write("Invalid option. Please enter 0, 1, or 2: ");
        }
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
