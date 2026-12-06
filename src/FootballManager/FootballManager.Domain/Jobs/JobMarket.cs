namespace FootballManager.Domain.Jobs;

/// <summary>The user's manager and the jobs the game lists as open to him, as its jobs screen shows them.</summary>
public class JobMarket
{
    public ManagerProfile Manager { get; set; } = new();

    /// <summary>How many jobs the game lists as available (the list may be cut short by a limit).</summary>
    public int TotalAvailable { get; set; }

    /// <summary>How many jobs the user has applied for.</summary>
    public int? Applied { get; set; }

    public List<AvailableJob> Jobs { get; set; } = [];

    /// <summary>The jobs he has applied for and is waiting to hear about; the game lists them apart from the open ones.</summary>
    public List<AppliedJob> AppliedJobs { get; set; } = [];
}
