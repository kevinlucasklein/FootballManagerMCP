namespace FootballManager.Domain.Jobs;

/// <summary>A job the manager has applied for.</summary>
public class AppliedJob
{
    public int TeamId { get; set; }
    public string Team { get; set; } = string.Empty;
}
