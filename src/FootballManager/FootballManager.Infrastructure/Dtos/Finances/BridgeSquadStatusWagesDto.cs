namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>The basic wages of one squad status, per week, as the wages screen writes them; "Overall" sums them.</summary>
internal sealed class BridgeSquadStatusWagesDto
{
    public string? Name { get; set; }
    public int? Quantity { get; set; }
    public string? AverageBasicWage { get; set; }
    public string? HighestBasicWage { get; set; }
    public string? AdvisedMaxBasicWage { get; set; }
    public bool? IsOverWages { get; set; }
}
