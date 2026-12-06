namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A line of the debts and loans table, its amounts written in the display currency; "Overall" sums them.</summary>
internal sealed class BridgeDebtDto
{
    public string? Title { get; set; }
    public string? RemainingDebt { get; set; }
    public string? PayablePerMonth { get; set; }
    public string? Interest { get; set; }
}
