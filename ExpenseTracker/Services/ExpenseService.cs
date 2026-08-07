using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services;

public class ExpenseService
{
    private readonly string _filePath;
    private List<Expense> _expenses = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public ExpenseService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _filePath = Path.Combine(dataDir, "expenses.json");
        LoadFromDisk();
    }

    private void LoadFromDisk()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _expenses = JsonSerializer.Deserialize<List<Expense>>(json) ?? new();
        }
    }

    private async Task SaveToDiskAsync()
    {
        var json = JsonSerializer.Serialize(_expenses, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    public List<Expense> GetAll() =>
        _expenses.OrderByDescending(e => e.Date).ToList();

    public async Task AddAsync(Expense expense)
    {
        await _lock.WaitAsync();
        try
        {
            _expenses.Add(expense);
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
            _expenses.RemoveAll(e => e.Id == id);
            await SaveToDiskAsync();
        }
        finally
        {
            _lock.Release();
        }
    }
    public async Task ClearAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            _expenses.Clear();
            await SaveToDiskAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public decimal GetTotal() => _expenses.Sum(e => e.Amount);
}