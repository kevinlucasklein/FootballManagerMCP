namespace FootballManager.Domain.MatchDay;

/// <summary>
/// The match the user's team is playing, as it stands: the clock and score, both teams side by side (shape, stats,
/// where the ball is played, every player), the user's tactic and options left, the assistant's advice, the weather,
/// and the league as it would stand.
/// </summary>
public class LiveMatch
{
    public string? Competition { get; set; }

    /// <summary>The game's period, e.g. "FirstHalf", "HalfTime", "SecondHalf".</summary>
    public string? Period { get; set; }

    /// <summary>The match clock as the game shows it, without added time, e.g. "67:12".</summary>
    public string? Clock { get; set; }

    public int? Minute { get; set; }

    /// <summary>The minutes added at the end of this half, once the board is up.</summary>
    public int? AddedTime { get; set; }

    public bool IsExtraTime { get; set; }

    public bool UserIsHome { get; set; }

    /// <summary>The user's team.</summary>
    public required LiveTeam Us { get; set; }

    /// <summary>The opponent.</summary>
    public required LiveTeam Them { get; set; }

    public LiveTactic? Tactic { get; set; }

    /// <summary>What the assistant has said during the match, oldest first, each with the change he proposes.</summary>
    public List<MatchAdvice> AssistantAdvice { get; set; } = [];

    /// <summary>The game's suggested opposition instructions, e.g. pressing a player.</summary>
    public List<string> OppositionInstructionSuggestions { get; set; } = [];

    /// <summary>The analysts' summary of where each side has the ball.</summary>
    public string? ActionZonesSummary { get; set; }

    /// <summary>The latest line of commentary.</summary>
    public string? LatestCommentary { get; set; }

    /// <summary>E.g. "Strong Wind, Downpour 51°F".</summary>
    public string? Weather { get; set; }

    /// <summary>The pre-match odds.</summary>
    public MatchOdds? Odds { get; set; }

    /// <summary>The user's team in the league table as it would stand on the current scores.</summary>
    public LeagueStanding? Standing { get; set; }

    /// <summary>The other matches of the round, e.g. "Holywell Town 0-0 Porthmadog".</summary>
    public List<string> OtherScores { get; set; } = [];
}
