namespace FootballManager.Domain.Finances;

/// <summary>One line of an income or expenditure breakdown, e.g. "Gate Receipts".</summary>
public class FinanceLine
{
    public string Name { get; set; } = string.Empty;

    /// <summary>The amount as the game writes it, e.g. "$8.2K".</summary>
    public string? Amount { get; set; }

    /// <summary>The amount in display currency, converted from the game's exact figure.</summary>
    public long? Value { get; set; }
}
