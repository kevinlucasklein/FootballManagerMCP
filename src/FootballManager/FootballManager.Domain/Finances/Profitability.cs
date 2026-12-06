namespace FootballManager.Domain.Finances;

/// <summary>
/// Whether the club pays its way, worked out from its monthly figures: the monthly gap to close, where the money goes
/// (and which of it the user controls), where it comes from, and the board's forecast against the record. Amounts are
/// in the user's display currency.
/// </summary>
public class Profitability
{
    public string Club { get; set; } = string.Empty;
    public string? Currency { get; set; }
    public long? Balance { get; set; }

    /// <summary>The last whole months (up to 12), oldest first, with their totals.</summary>
    public PeriodNet? LastTwelveMonths { get; set; }

    /// <summary>The last three whole months.</summary>
    public PeriodNet? LastThreeMonths { get; set; }

    /// <summary>What has to be found each month to break even, from the last whole months: 0 when they made money.</summary>
    public long? MonthlyGap { get; set; }

    /// <summary>The month so far.</summary>
    public long? ThisMonthSoFar { get; set; }

    public List<MonthNet> WorstMonths { get; set; } = [];
    public List<MonthNet> BestMonths { get; set; } = [];

    /// <summary>Last month's spending by line, biggest first, each marked as the user's lever or a fixed cost.</summary>
    public List<CostLine> LastMonthSpending { get; set; } = [];

    /// <summary>Last month's spending the user controls and the rest.</summary>
    public long? LastMonthControllable { get; set; }
    public long? LastMonthFixed { get; set; }

    /// <summary>Last month's income by line, biggest first.</summary>
    public List<CostLine> LastMonthIncome { get; set; } = [];

    /// <summary>The player salaries of an average month (the line only: not staff, not bonuses).</summary>
    public long? AverageMonthlyPlayerSalaries { get; set; }

    /// <summary>The board's profit or loss forecast for this season, and how it compares with the record.</summary>
    public long? BoardForecastThisSeason { get; set; }
    public string? ForecastCheck { get; set; }

    /// <summary>What's left of the wage budget, as the game writes it.</summary>
    public string? WageBudgetRemaining { get; set; }

    /// <summary>Caveats about the figures, e.g. too few months to judge a season.</summary>
    public List<string> Notes { get; set; } = [];
}
