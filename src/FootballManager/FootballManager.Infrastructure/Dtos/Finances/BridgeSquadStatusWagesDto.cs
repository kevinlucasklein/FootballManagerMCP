namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>The basic wages of one squad status, as the wages screen writes them (over its wage period); "Overall" sums them.</summary>
internal sealed class BridgeSquadStatusWagesDto
{
    public string? Name { get; set; }
    public int? Quantity { get; set; }
    public string? AverageBasicWage { get; set; }
    public string? HighestBasicWage { get; set; }
    public string? AdvisedMaxBasicWage { get; set; }
    public bool? IsOverWages { get; set; }
}
