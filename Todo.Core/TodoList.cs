using System.IO;
using System.Text.Json;

namespace Todo.Core;

public class TodoList
{
    private readonly List<TodoItem> _items = new();

    public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

    public TodoItem Add(string title)
    {
        var item = new TodoItem(title);
        _items.Add(item);
        return item;
    }

    public bool Remove(Guid id) => _items.RemoveAll(i => i.Id == id) > 0;

    public IEnumerable<TodoItem> Find(string substring) =>
        _items.Where(i => i.Title.Contains(substring ?? string.Empty,
            StringComparison.OrdinalIgnoreCase));

    public int Count => _items.Count;

    public void Save(string path)
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(Items, options);
        string filePath = Path.GetFullPath(path);
        string tempPath = filePath + "." + Guid.NewGuid() + ".tmp";

        try
        {
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, filePath, overwrite: true);
        }
        finally
        {
            File.Delete(tempPath);
        }
    }

    public void Load(string path)
    {
        string json = File.ReadAllText(path);
        List<TodoItem> loadedItems = JsonSerializer.Deserialize<List<TodoItem>>(json) ?? throw new InvalidDataException("В файле нет списка задач");

        _items.Clear();
        _items.AddRange(loadedItems);
    }
}
