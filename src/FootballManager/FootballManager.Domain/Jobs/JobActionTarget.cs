using FootballManager.Domain.Scouting;

namespace FootballManager.Domain.Jobs;

/// <summary>An open job and the menu entry the game offers for an action on it, as found before running it.</summary>
public class JobActionTarget
{
    public int TeamId { get; set; }
    public string Team { get; set; } = string.Empty;

    /// <summary>He has applied for it already: the game no longer lists it as open.</summary>
    public bool AlreadyApplied { get; set; }

    /// <summary>The entry, or null when the game doesn't offer the action for this job now.</summary>
    public MenuEntry? Entry { get; set; }
}
