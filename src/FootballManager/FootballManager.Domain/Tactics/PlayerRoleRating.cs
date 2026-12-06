namespace FootballManager.Domain.Tactics;

/// <summary>A squad player's rating in a role, 0-20.</summary>
public class PlayerRoleRating
{
    public int PlayerId { get; set; }
    public required string Name { get; set; }
    public required Rating Rating { get; set; }

    /// <summary>A player of one of the club's other teams (youth or reserve), rated on the first team's scale.</summary>
    public bool IsYouth { get; set; }

    /// <summary>That team's name, e.g. "Caersws U19s"; null for the first team.</summary>
    public string? Team { get; set; }
}
