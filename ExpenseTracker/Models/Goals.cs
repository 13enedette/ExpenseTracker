namespace ExpenseTracker.Models;

public class Goal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal SavedAmount { get; set; }
    public DateTime? TargetDate { get; set; }
}