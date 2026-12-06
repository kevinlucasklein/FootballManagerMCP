namespace FootballManager.Api.Responses.Jobs;

public class AvailableJobResponse
{
    public int? TeamId { get; set; }
    public required string Team { get; set; }
    public string? Division { get; set; }
    public string? Nation { get; set; }
    public int? LeaguePosition { get; set; }

    /// <summary>0 to 10,000; none for a national team.</summary>
    public int? ClubReputation { get; set; }

    public int? DivisionReputation { get; set; }

    /// <summary>The club's reputation less the manager's.</summary>
    public int? ReputationGap { get; set; }

    /// <summary>Comfortable, Realistic, Stretch, LongShot or Unknown.</summary>
    public required string Fit { get; set; }
}
