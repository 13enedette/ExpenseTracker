namespace ExpenseTracker.Models;

public class Budget
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CategoryName { get; set; } = string.Empty;
    public decimal MonthlyLimit { get; set; }
}