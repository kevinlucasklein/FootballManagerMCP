namespace FootballManager.Api.Responses.Finances;

/// <summary>Per year, as the game writes the amounts.</summary>
public class PayrollResponse
{
    public string? Budget { get; set; }
    public string? Total { get; set; }
    public string? Committed { get; set; }
    public string? Remaining { get; set; }
    public string? NextSeasonBudget { get; set; }
    public decimal? BudgetUsedPercent { get; set; }
    public bool IsOverBudget { get; set; }

    /// <summary>Basic wages by squad status, over the period the game writes wages in, for the statuses the squad has players in.</summary>
    public List<SquadStatusWagesResponse> ByStatus { get; set; } = [];
}
