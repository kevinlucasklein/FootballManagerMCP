namespace FootballManager.Domain.Finances;

/// <summary>A past month's totals, from the finances screen's history graphs.</summary>
public class MonthTotals
{
    /// <summary>The month's first day, e.g. "2027-08-01".</summary>
    public string Month { get; set; } = string.Empty;

    public long? Income { get; set; }
    public long? Expenditure { get; set; }

    /// <summary>The players' salaries that month (the "Player Salaries" line; staff salaries and bonuses aren't in it).</summary>
    public long? PlayerSalaries { get; set; }

    public long? Net => Income is { } income && Expenditure is { } expenditure ? income - expenditure : null;
}
