using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Jobs;

/// <summary>The user's manager, as his profile shows him.</summary>
internal sealed class BridgeManagerDto
{
    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(GameConstants.Age)]
    public int? Age { get; set; }

    [JsonPropertyName(JobsConstants.IsUnemployed)]
    public bool? IsUnemployed { get; set; }

    [JsonPropertyName(JobsConstants.Job)]
    public string? Job { get; set; }

    [JsonPropertyName(JobsConstants.Club)]
    public string? Club { get; set; }

    [JsonPropertyName(JobsConstants.ClubDivision)]
    public string? Division { get; set; }

    [JsonPropertyName(JobsConstants.ClubReputation)]
    public int? ClubReputation { get; set; }

    [JsonPropertyName(JobsConstants.Reputation)]
    public int? Reputation { get; set; }

    [JsonPropertyName(JobsConstants.TacticalStyle)]
    public string? TacticalStyle { get; set; }

    [JsonPropertyName(JobsConstants.Personality)]
    public string? Personality { get; set; }

    [JsonPropertyName(JobsConstants.Languages)]
    public string? Languages { get; set; }

    [JsonPropertyName(JobsConstants.AppliedCount)]
    public int? Applied { get; set; }
}
