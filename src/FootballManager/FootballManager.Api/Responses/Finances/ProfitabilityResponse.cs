namespace FootballManager.Api.Responses.Finances;

public class ProfitabilityResponse
{
    public required string Club { get; set; }
    public string? Currency { get; set; }
    public long? Balance { get; set; }
    public PeriodNetResponse? LastTwelveMonths { get; set; }
    public PeriodNetResponse? LastThreeMonths { get; set; }

    /// <summary>What has to be found each month to break even; 0 when the club makes money.</summary>
    public long? MonthlyGap { get; set; }

    public long? ThisMonthSoFar { get; set; }
    public List<MonthNetResponse> WorstMonths { get; set; } = [];
    public List<MonthNetResponse> BestMonths { get; set; } = [];
    public List<CostLineResponse> LastMonthSpending { get; set; } = [];
    public long? LastMonthControllable { get; set; }
    public long? LastMonthFixed { get; set; }
    public List<CostLineResponse> LastMonthIncome { get; set; } = [];
    public long? AverageMonthlyPlayerSalaries { get; set; }
    public long? BoardForecastThisSeason { get; set; }
    public string? ForecastCheck { get; set; }
    public string? WageBudgetRemaining { get; set; }
    public List<string> Notes { get; set; } = [];
}
