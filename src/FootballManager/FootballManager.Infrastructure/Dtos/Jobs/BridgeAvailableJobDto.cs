using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Jobs;

/// <summary>A job of the jobs screen's available list: a team without a manager.</summary>
internal sealed class BridgeAvailableJobDto
{
    [JsonPropertyName(JobsConstants.TeamId)]
    public int? TeamId { get; set; }

    [JsonPropertyName(JobsConstants.Team)]
    public string? Team { get; set; }

    [JsonPropertyName(JobsConstants.Division)]
    public string? Division { get; set; }

    [JsonPropertyName(JobsConstants.Nation)]
    public string? Nation { get; set; }

    [JsonPropertyName(JobsConstants.LeaguePosition)]
    public int? LeaguePosition { get; set; }

    [JsonPropertyName(JobsConstants.TeamClubReputation)]
    public int? ClubReputation { get; set; }

    [JsonPropertyName(JobsConstants.DivisionReputation)]
    public int? DivisionReputation { get; set; }
}
