namespace FootballManager.Api.Responses.Tactics;

public class PlayerRoleRatingResponse
{
    public int PlayerId { get; set; }
    public required string Name { get; set; }

    /// <summary>0-20, the game's stars (20 = five).</summary>
    public required string Rating { get; set; }

    /// <summary>Of one of the club's other teams (youth or reserve); only sent when true.</summary>
    public bool? IsYouth { get; set; }

    /// <summary>That team, e.g. "Caersws U19s".</summary>
    public string? Team { get; set; }
}
