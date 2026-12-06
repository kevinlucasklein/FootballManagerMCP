namespace FootballManager.Domain.MatchDay;

/// <summary>A player in the live match, on the pitch or on the bench.</summary>
public class LivePlayer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>His position code on the pitch (e.g. "DCL", "AMR"); null on the bench or once off.</summary>
    public string? Position { get; set; }

    public bool OnPitch { get; set; }
    public int? CameOnMinute { get; set; }
    public int? WentOffMinute { get; set; }

    /// <summary>Condition, 0-100.</summary>
    public int? Condition { get; set; }

    /// <summary>E.g. "Peak", "Excellent", "Good", "Tired".</summary>
    public string? ConditionText { get; set; }

    /// <summary>His match rating so far; none before he plays.</summary>
    public double? Rating { get; set; }

    /// <summary>Match sharpness, 0-100.</summary>
    public int? Sharpness { get; set; }

    /// <summary>The game's morale number for him in the match: higher is better.</summary>
    public int? Morale { get; set; }

    /// <summary>His body language as the game shows it, e.g. "Normal", "Nervous", "Confident".</summary>
    public string? BodyLanguage { get; set; }

    /// <summary>The game's verdict on his match, e.g. "Playing okay.".</summary>
    public string? Performance { get; set; }

    public bool YellowCard { get; set; }
    public bool RedCard { get; set; }
    public bool Injured { get; set; }

    /// <summary>His match numbers by the game's names (KeyPasses, PossessionWon, ExpectedGoals...), the non-zero ones.</summary>
    public Dictionary<string, double> Stats { get; set; } = [];

    /// <summary>His average spot with the ball.</summary>
    public PitchSpot? InPossession { get; set; }

    /// <summary>His average spot without it.</summary>
    public PitchSpot? OutOfPossession { get; set; }
}
