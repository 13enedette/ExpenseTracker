using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services;

public class GoalService
{
    private readonly string _filePath;
    private List<Goal> _goals = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public GoalService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _filePath = Path.Combine(dataDir, "goals.json");
        LoadFromDisk();
    }

    private void LoadFromDisk()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _goals = JsonSerializer.Deserialize<List<Goal>>(json) ?? new();
        }
    }

    private async Task SaveToDiskAsync()
    {
        var json = JsonSerializer.Serialize(_goals, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    public List<Goal> GetAll() => _goals.ToList();

    public async Task AddAsync(Goal goal)
    {
        await _lock.WaitAsync();
        try
        {
            _goals.Add(goal);
            await SaveToDiskAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task AddContributionAsync(Guid id, decimal amount)
    {
        await _lock.WaitAsync();
        try
        {
            var goal = _goals.FirstOrDefault(g => g.Id == id);
            if (goal != null)
            {
                goal.SavedAmount += amount;
                await SaveToDiskAsync();
            }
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
            _goals.RemoveAll(g => g.Id == id);
            await SaveToDiskAsync();
        }
        finally
        {
            _lock.Release();
        }
    }
}