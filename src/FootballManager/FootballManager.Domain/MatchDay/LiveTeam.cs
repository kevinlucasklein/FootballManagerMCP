namespace FootballManager.Domain.MatchDay;

/// <summary>One side of the live match.</summary>
public class LiveTeam
{
    public required string Name { get; set; }
    public bool IsHome { get; set; }
    public int? Goals { get; set; }

    /// <summary>The shape its positions make, e.g. "4-1-2-2-1" (defence to attack, goalkeeper left out).</summary>
    public string? Shape { get; set; }

    /// <summary>The game's team numbers by its names (TotalShots, ExpectedGoals, OppositionPassesPerDefensiveAction...).</summary>
    public Dictionary<string, double> Stats { get; set; } = [];

    /// <summary>Where it has the ball, by third of the pitch.</summary>
    public ActionZones? ActionZones { get; set; }

    /// <summary>The players on the pitch in position order, then those who went off, then the bench.</summary>
    public List<LivePlayer> Players { get; set; } = [];
}
