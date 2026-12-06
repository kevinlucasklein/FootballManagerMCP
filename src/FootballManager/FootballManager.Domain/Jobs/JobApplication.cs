namespace FootballManager.Domain.Jobs;

/// <summary>What an action on an open job did, or would do on a dry run.</summary>
public class JobApplication
{
    public int TeamId { get; set; }
    public string Team { get; set; } = string.Empty;
    public JobAction Action { get; set; }

    /// <summary>The question the game asks before it runs the action, in its display language.</summary>
    public string? Confirmation { get; set; }

    /// <summary>The action was sent to the game (false on a dry run).</summary>
    public bool Sent { get; set; }

    /// <summary>How many jobs he had applied for before, and after; an application raises it by one.</summary>
    public int? AppliedBefore { get; set; }
    public int? AppliedAfter { get; set; }
}
