namespace FootballManager.Domain.Finances;

/// <summary>One of the club's sponsorship deals.</summary>
public class Sponsorship
{
    /// <summary>What it sponsors, e.g. "Main Kit".</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>As the game writes it, e.g. "$8.84K".</summary>
    public string? PerSeason { get; set; }

    /// <summary>The whole deal's value over its duration.</summary>
    public long? TotalValue { get; set; }

    public string? Duration { get; set; }
    public string? EndDate { get; set; }
}
