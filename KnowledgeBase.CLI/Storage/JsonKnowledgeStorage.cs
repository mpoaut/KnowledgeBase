using System.Text.Json;
using KnowledgeBase.CLI.Models;

namespace KnowledgeBase.CLI.Storage;

public sealed class JsonKnowledgeStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonKnowledgeStorage(string filePath)
    {
        _filePath = filePath;
    }

    public IReadOnlyList<KnowledgeItem> LoadItems()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        var items = JsonSerializer.Deserialize<List<KnowledgeItem>>(json, SerializerOptions);
        return items ?? [];
    }

    public void SaveItems(IEnumerable<KnowledgeItem> items)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(items, SerializerOptions);
        File.WriteAllText(_filePath, json);
    }
}
