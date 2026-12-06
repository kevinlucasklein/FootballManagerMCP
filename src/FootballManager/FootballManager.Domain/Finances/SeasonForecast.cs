namespace FootballManager.Domain.Finances;

/// <summary>The board's forecast of one season's accounts, as the finances screen's projections show it.</summary>
public class SeasonForecast
{
    /// <summary>The season, e.g. "2027/28".</summary>
    public string Season { get; set; } = string.Empty;

    public long? Turnover { get; set; }
    public long? Expenditure { get; set; }
    public long? WageCosts { get; set; }

    /// <summary>The forecast profit (negative: a loss) over the season.</summary>
    public long? ProfitLoss { get; set; }
}
