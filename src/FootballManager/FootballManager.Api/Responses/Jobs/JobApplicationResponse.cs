namespace FootballManager.Api.Responses.Jobs;

public class JobApplicationResponse
{
    public int TeamId { get; set; }
    public required string Team { get; set; }

    /// <summary>Apply or DeclareInterest.</summary>
    public required string Action { get; set; }

    /// <summary>The question the game asks before running it.</summary>
    public string? Confirmation { get; set; }

    /// <summary>The action was sent to the game; false on a dry run.</summary>
    public bool Sent { get; set; }

    public int? AppliedBefore { get; set; }
    public int? AppliedAfter { get; set; }
}
