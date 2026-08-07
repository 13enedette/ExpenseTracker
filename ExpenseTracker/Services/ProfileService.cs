using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services;

public class ProfileService
{
    private readonly string _filePath;
    private UserProfile _profile = new();

    public event Action? OnChange;

    public ProfileService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _filePath = Path.Combine(dataDir, "profile.json");
        LoadFromDisk();
    }

    private void LoadFromDisk()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _profile = JsonSerializer.Deserialize<UserProfile>(json) ?? new();
        }
    }

    private async Task SaveToDiskAsync()
    {
        var json = JsonSerializer.Serialize(_profile, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    public UserProfile Get() => _profile;

    public async Task UpdateAsync(string displayName, string greeting)
    {
        _profile.DisplayName = string.IsNullOrWhiteSpace(displayName) ? _profile.DisplayName : displayName.Trim();
        _profile.Greeting = string.IsNullOrWhiteSpace(greeting) ? _profile.Greeting : greeting.Trim();
        await SaveToDiskAsync();
        OnChange?.Invoke();
    }
}