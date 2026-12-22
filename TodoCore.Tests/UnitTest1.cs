using System.IO;
using System.Text.Json;

namespace Todo.Core.Tests;

public class TodoListTests
{
    [Fact]
    public void Add_IncreasesCount()
    {
        var list = new TodoList();
        list.Add(" task ");
        Assert.Equal(1, list.Count);
        Assert.Equal("task", list.Items.First().Title);
    }

    [Fact]
    public void Remove_ById_Works()
    {
        var list = new TodoList();
        var item = list.Add("a");
        Assert.True(list.Remove(item.Id));
        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void Find_ReturnsMatches()
    {
        var list = new TodoList();
        list.Add("Buy milk");
        list.Add("Read book");
        var found = list.Find("buy").ToList();
        Assert.Single(found);
        Assert.Equal("Buy milk", found[0].Title);
    }

    [Fact]
    public void Save_WritesTaskToJson()
    {
        string path = Path.GetTempFileName();

        try
        {
            TodoList list = new TodoList();
            list.Add("Buy milk");

            list.Save(path);

            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
            JsonElement task = document.RootElement[0];

            Assert.Equal("Buy milk", task.GetProperty("Title").GetString());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_RestoresSavedTask()
    {
        string path = Path.GetTempFileName();

        try
        {
            TodoList list = new TodoList();
            TodoItem item = list.Add("Buy milk");
            item.MarkDone();
            list.Save(path);

            TodoList loadedList = new TodoList();
            loadedList.Add("Old task");
            loadedList.Load(path);

            TodoItem loadedItem = Assert.Single(loadedList.Items);
            Assert.Equal(item.Id, loadedItem.Id);
            Assert.Equal(item.Title, loadedItem.Title);
            Assert.True(loadedItem.IsDone);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
