using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services;

public class CategoryService
{
    private readonly string _filePath;
    private List<Category> _categories = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    private static readonly string[] DefaultColors =
        { "#F0C75E", "#D98E73", "#B5623F", "#8C7F6C", "#5C7A3F", "#7A93A6" };

    public CategoryService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _filePath = Path.Combine(dataDir, "categories.json");
        LoadFromDisk();

        if (_categories.Count == 0)
        {
            SeedDefaults();
        }
    }

    private void SeedDefaults()
    {
        var defaults = new[] { "General", "Food", "Transport", "Bills" };
        for (int i = 0; i < defaults.Length; i++)
        {
            _categories.Add(new Category
            {
                Name = defaults[i],
                ColorHex = DefaultColors[i % DefaultColors.Length]
            });
        }
        SaveToDiskAsync().GetAwaiter().GetResult();
    }

    private void LoadFromDisk()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new();
        }
    }

    private async Task SaveToDiskAsync()
    {
        var json = JsonSerializer.Serialize(_categories, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    public List<Category> GetAll() =>
        _categories.OrderBy(c => c.Name).ToList();

    public async Task AddAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        if (_categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) return;

        await _lock.WaitAsync();
        try
        {
            var color = DefaultColors[_categories.Count % DefaultColors.Length];
            _categories.Add(new Category { Name = name.Trim(), ColorHex = color });
            await SaveToDiskAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        await _lock.WaitAsync();
        try
        {
            _categories.RemoveAll(c => c.Id == id);
            await SaveToDiskAsync();
        }
        finally
        {
            _lock.Release();
        }
    }
}