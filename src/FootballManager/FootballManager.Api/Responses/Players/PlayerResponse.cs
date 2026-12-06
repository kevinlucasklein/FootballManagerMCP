namespace FootballManager.Api.Responses.Players;

public class PlayerResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }

    /// <summary>His club team when it isn't the first team, e.g. "Caersws U19s".</summary>
    public string? Team { get; set; }
    public int? Age { get; set; }
    public string? Positions { get; set; }
    public string? BestRole { get; set; }
    public string? Personality { get; set; }
    public string? Morale { get; set; }
    public int? Condition { get; set; }
    public int? MatchSharpness { get; set; }
    public bool IsInjured { get; set; }
    public double? AverageRating { get; set; }

    /// <summary>The statuses the game shows for them; null when there are none.</summary>
    public List<PlayerStatusResponse>? Statuses { get; set; }

    /// <summary>Only for a player on trial at the club: the day his trial ends.</summary>
    public string? TrialUntil { get; set; }

    /// <summary>Category ("technical", "mental", ...) to attribute name to value: "12", "11-14" or null if masked.</summary>
    public Dictionary<string, Dictionary<string, string?>>? Attributes { get; set; }

    /// <summary>This season, all competitive matches for the club together.</summary>
    public PlayerSeasonStatsResponse? SeasonStats { get; set; }

    /// <summary>Only with includeContracts.</summary>
    public PlayerContractResponse? Contract { get; set; }

    public int? CurrentAbility { get; set; }
    public int? PotentialAbility { get; set; }
}
