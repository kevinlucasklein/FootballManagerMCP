namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>The wages screen's summary, its amounts per year written in the display currency.</summary>
internal sealed class BridgeWagesDto
{
    public string? CurrentWageBudgetValue { get; set; }
    public string? CurrentWageTotalValue { get; set; }
    public string? CommittedWageTotalValue { get; set; }
    public string? RemainingBudgetValue { get; set; }
    public string? NextSeasonWageBudgetValue { get; set; }
    public decimal? WageBudgetPercentage { get; set; }
    public bool? IsTotalBudgetOverWages { get; set; }
    public List<BridgeSquadStatusWagesDto>? PlayerTypeWageData { get; set; }
}
