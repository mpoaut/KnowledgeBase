
using KnowledgeBase.CLI.Cli;
using KnowledgeBase.CLI.Models;
using KnowledgeBase.CLI.Services;
using KnowledgeBase.CLI.Storage;
using System.Text.Json;

var dataFilePath = Path.Combine(Environment.CurrentDirectory, "knowledge-items.json");
var storage = new JsonKnowledgeStorage(dataFilePath);

IReadOnlyList<KnowledgeItem> seedItems;
try
{
    seedItems = storage.LoadItems();
}
catch (Exception ex) when (ex is IOException or JsonException)
{
    Console.WriteLine($"Failed to load data file '{dataFilePath}': {ex.Message}");
    seedItems = [];
}

var knowledgeService = new KnowledgeService(seedItems);

try
{
    var app = new ConsoleApp(knowledgeService);
    app.Run();
}
finally
{
    try
    {
        storage.SaveItems(knowledgeService.GetAllItems());
    }
    catch (Exception ex) when (ex is IOException or JsonException)
    {
        Console.WriteLine($"Failed to save data file '{dataFilePath}': {ex.Message}");
    }
}
