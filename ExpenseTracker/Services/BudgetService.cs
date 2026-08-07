using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services;

public class BudgetService
{
    private readonly string _filePath;
    private List<Budget> _budgets = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public BudgetService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _filePath = Path.Combine(dataDir, "budgets.json");
        LoadFromDisk();
    }

    private void LoadFromDisk()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _budgets = JsonSerializer.Deserialize<List<Budget>>(json) ?? new();
        }
    }

    private async Task SaveToDiskAsync()
    {
        var json = JsonSerializer.Serialize(_budgets, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    public List<Budget> GetAll() => _budgets.ToList();

    public Budget? GetForCategory(string categoryName) =>
        _budgets.FirstOrDefault(b => b.CategoryName.Equals(categoryName, StringComparison.OrdinalIgnoreCase));

    public async Task SetLimitAsync(string categoryName, decimal limit)
    {
        await _lock.WaitAsync();
        try
        {
            var existing = _budgets.FirstOrDefault(b => b.CategoryName.Equals(categoryName, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                existing.MonthlyLimit = limit;
            }
            else
            {
                _budgets.Add(new Budget { CategoryName = categoryName, MonthlyLimit = limit });
            }
            await SaveToDiskAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task RemoveAsync(string categoryName)
    {
        await _lock.WaitAsync();
        try
        {
            _budgets.RemoveAll(b => b.CategoryName.Equals(categoryName, StringComparison.OrdinalIgnoreCase));
            await SaveToDiskAsync();
        }
        finally
        {
            _lock.Release();
        }
    }
}