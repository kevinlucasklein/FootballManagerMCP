namespace FootballManager.Api.Responses.Finances;

public class SquadStatusWagesResponse
{
    public required string Status { get; set; }
    public int Players { get; set; }
    public string? Average { get; set; }
    public string? Highest { get; set; }
    public string? AdvisedMaximum { get; set; }

    /// <summary>Only sent when true.</summary>
    public bool? IsOverAdvised { get; set; }
}
