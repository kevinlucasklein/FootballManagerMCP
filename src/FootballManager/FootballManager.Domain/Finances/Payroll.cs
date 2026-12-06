namespace FootballManager.Domain.Finances;

/// <summary>The club's wage bill against the board's budget, per year, as the game writes the amounts.</summary>
public class Payroll
{
    public string? Budget { get; set; }

    /// <summary>What the squad is paid now, bonuses included.</summary>
    public string? Total { get; set; }

    /// <summary>What the club has committed to pay, signings agreed included.</summary>
    public string? Committed { get; set; }

    public string? Remaining { get; set; }
    public string? NextSeasonBudget { get; set; }

    /// <summary>The share of the budget spent.</summary>
    public decimal? BudgetUsedPercent { get; set; }

    public bool IsOverBudget { get; set; }

    /// <summary>Wages by squad status, for the statuses the squad has players in.</summary>
    public List<SquadStatusWages> ByStatus { get; set; } = [];
}
