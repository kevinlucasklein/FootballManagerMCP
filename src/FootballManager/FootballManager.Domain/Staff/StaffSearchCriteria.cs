namespace FootballManager.Domain.Staff;

/// <summary>What to run the game's staff search with; what isn't given is switched off.</summary>
public class StaffSearchCriteria
{
    public StaffSearchRole? Role { get; set; }

    /// <summary>Only people out of work.</summary>
    public bool OutOfWorkOnly { get; set; }

    /// <summary>The lowest reputation a person may have.</summary>
    public StaffReputation? MinReputation { get; set; }
}
