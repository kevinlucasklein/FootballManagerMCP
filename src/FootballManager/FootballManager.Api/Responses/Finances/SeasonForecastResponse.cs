namespace FootballManager.Api.Responses.Finances;

public class SeasonForecastResponse
{
    /// <summary>E.g. "2027/28".</summary>
    public required string Season { get; set; }

    public long? Turnover { get; set; }
    public long? Expenditure { get; set; }
    public long? WageCosts { get; set; }

    /// <summary>Negative: a forecast loss.</summary>
    public long? ProfitLoss { get; set; }
}
