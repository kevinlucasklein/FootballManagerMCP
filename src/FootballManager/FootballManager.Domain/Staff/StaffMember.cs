using FootballManager.Domain.Players;

namespace FootballManager.Domain.Staff;

/// <summary>A member of the club's staff: his job, his contract and his attributes.</summary>
public class StaffMember
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }

    /// <summary>E.g. "Assistant Coach", "Physio", "Under 19s Assistant Coach".</summary>
    public string? Job { get; set; }

    public string? Personality { get; set; }

    /// <summary>The user's own manager.</summary>
    public bool IsUser { get; set; }

    /// <summary>His contract: kind, term, end date and wage as the game writes them.</summary>
    public PlayerContract? Contract { get; set; }

    /// <summary>His attributes, 1 to 20, by group (Coaching, Mental, Medical, Knowledge) and name.</summary>
    public Dictionary<string, Dictionary<string, int>> Attributes { get; set; } = [];
}
