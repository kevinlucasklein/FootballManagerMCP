namespace FootballManager.Domain.Jobs;

/// <summary>The user's manager: who he is, his standing and his staff attributes.</summary>
public class ManagerProfile
{
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }

    /// <summary>His role at his club, e.g. "Head Coach".</summary>
    public string? Job { get; set; }

    public bool IsUnemployed { get; set; }
    public string? Club { get; set; }
    public string? Division { get; set; }

    /// <summary>His club's reputation, 0 to 10,000.</summary>
    public int? ClubReputation { get; set; }

    /// <summary>His reputation on the same 0 to 10,000 scale as a club's: the one boards weigh up.</summary>
    public int? Reputation { get; set; }

    /// <summary>The tactical style the game says he leans to, e.g. "Wing Play".</summary>
    public string? TacticalStyle { get; set; }

    /// <summary>"Casual", as the game describes him.</summary>
    public string? Personality { get; set; }

    /// <summary>"English (Fluent), Spanish (Fluent)": which nations' dressing rooms he can talk to.</summary>
    public string? Languages { get; set; }

    /// <summary>
    /// His coaching and mental attributes, 1 to 20, by the names his profile gives them. The profile shows each as a
    /// band: 1 to 3 is "Unsuited", 4 "Reasonable".
    /// </summary>
    public Dictionary<string, int> Attributes { get; set; } = [];

    /// <summary>His career, newest first: one entry per club or nation and season.</summary>
    public List<ManagerCareerEntry> Career { get; set; } = [];
}
