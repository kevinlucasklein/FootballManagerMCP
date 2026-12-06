namespace FootballManager.Api.Responses.Jobs;

public class ManagerProfileResponse
{
    public required string Name { get; set; }
    public int? Age { get; set; }
    public string? Job { get; set; }
    public bool IsUnemployed { get; set; }
    public string? Club { get; set; }
    public string? Division { get; set; }

    /// <summary>His club's reputation, 0 to 10,000.</summary>
    public int? ClubReputation { get; set; }

    /// <summary>His reputation, 0 to 10,000: the same scale as a club's.</summary>
    public int? Reputation { get; set; }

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

    /// <summary>Newest first.</summary>
    public List<ManagerCareerEntryResponse> Career { get; set; } = [];
}
