namespace FootballManager.Api.Responses.Finances;

public class SponsorshipResponse
{
    /// <summary>What it sponsors, e.g. "Main Kit".</summary>
    public required string Name { get; set; }

    /// <summary>As the game writes it, e.g. "$8.84K".</summary>
    public string? PerSeason { get; set; }

    /// <summary>The whole deal over its duration.</summary>
    public long? TotalValue { get; set; }

    public string? Duration { get; set; }
    public string? EndDate { get; set; }
}
