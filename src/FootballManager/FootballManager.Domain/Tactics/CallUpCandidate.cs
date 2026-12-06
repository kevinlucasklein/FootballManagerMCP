namespace FootballManager.Domain.Tactics;

/// <summary>A youth or reserve player worth calling up, at the slot he improves most.</summary>
public class CallUpCandidate
{
    public int PlayerId { get; set; }
    public required string Name { get; set; }

    /// <summary>The club team he plays for, e.g. "Caersws U19s".</summary>
    public string? Team { get; set; }

    /// <summary>The slot, e.g. "DCL", and its role.</summary>
    public required string Slot { get; set; }
    public required string Role { get; set; }
    public required Rating Rating { get; set; }
    public CallUpVerdict Verdict { get; set; }

    /// <summary>The first-teamer in the slot and the best first-teamer outside the eleven in that role.</summary>
    public RivalRating? Starter { get; set; }
    public RivalRating? Cover { get; set; }
}
