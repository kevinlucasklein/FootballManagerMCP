namespace FootballManager.Domain.Players;

/// <summary>One of the user's club's squads (the first team or its youth team), read live from the running game.</summary>
public class Squad
{
    public required string TeamName { get; set; }

    public SquadTeam Team { get; set; }

    /// <summary>For the youth teams, the teams read, as the game names them.</summary>
    public List<string> Teams { get; set; } = [];
    public List<Player> Players { get; set; } = [];

    /// <summary>True when hidden data was asked for but the game masked all of it (no In-Game Editor).</summary>
    public bool HiddenDataMasked { get; set; }
}
