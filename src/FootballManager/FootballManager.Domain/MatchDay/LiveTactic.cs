namespace FootballManager.Domain.MatchDay;

/// <summary>The user's tactic in the match and the options he has left.</summary>
public class LiveTactic
{
    public string? Name { get; set; }

    /// <summary>E.g. "Balanced".</summary>
    public string? Mentality { get; set; }

    /// <summary>The game's effectiveness score of the tactic as it is now, 0-100 (a range when the game is unsure).</summary>
    public string? Effectiveness { get; set; }

    public int? SubsRemaining { get; set; }

    /// <summary>Stoppages left to make changes at.</summary>
    public int? StoppagesRemaining { get; set; }
}
