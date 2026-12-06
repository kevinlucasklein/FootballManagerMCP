namespace FootballManager.Domain.Jobs;

/// <summary>A job the game lists as open: a club or national team without a manager.</summary>
public class AvailableJob
{
    public int? TeamId { get; set; }
    public string Team { get; set; } = string.Empty;
    public string? Division { get; set; }
    public string? Nation { get; set; }

    /// <summary>Where the team sits in its league now.</summary>
    public int? LeaguePosition { get; set; }

    /// <summary>The club's reputation, 0 to 10,000; none for a national team.</summary>
    public int? ClubReputation { get; set; }

    /// <summary>The league's reputation, as the game rates divisions.</summary>
    public int? DivisionReputation { get; set; }

    /// <summary>The club's reputation less the manager's: how far above his standing the job is.</summary>
    public int? ReputationGap { get; set; }

    public JobFit Fit { get; set; }
}
