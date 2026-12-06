using FootballManager.Api.Responses.Players;

namespace FootballManager.Api.Responses.Staff;

public class StaffMemberResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }
    public string? Job { get; set; }
    public string? Personality { get; set; }

    /// <summary>Only sent when true: the user's own manager.</summary>
    public bool? IsUser { get; set; }

    public PlayerContractResponse? Contract { get; set; }

    /// <summary>1 to 20, by group (Coaching, Mental, Medical, Knowledge) and name.</summary>
    public Dictionary<string, Dictionary<string, int>> Attributes { get; set; } = [];
}
