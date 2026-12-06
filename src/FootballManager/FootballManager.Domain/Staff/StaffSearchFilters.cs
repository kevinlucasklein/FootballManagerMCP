namespace FootballManager.Domain.Staff;

/// <summary>What the game's staff search filters on, as its screen holds it.</summary>
public class StaffSearchFilters
{
    public StaffSearchRole? Role { get; set; }

    /// <summary>The role as the game writes it, e.g. "Physio".</summary>
    public string? RoleName { get; set; }

    public bool OutOfWorkOnly { get; set; }

    /// <summary>
    /// The employment rule's setting when it isn't "out of work" (the game's "By Club" or "By Nation"), as the game
    /// writes it.
    /// </summary>
    public string? Employment { get; set; }

    public StaffReputation? MinReputation { get; set; }

    /// <summary>Conditions set in the game's filter editor that these fields don't show.</summary>
    public int OtherConditions { get; set; }
}
