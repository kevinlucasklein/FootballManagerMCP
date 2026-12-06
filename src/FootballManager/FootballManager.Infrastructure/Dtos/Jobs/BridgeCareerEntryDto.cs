using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Jobs;

/// <summary>A row of the manager's history: one season at one club or nation.</summary>
internal sealed class BridgeCareerEntryDto
{
    [JsonPropertyName(JobsConstants.Season)]
    public string? Season { get; set; }

    [JsonPropertyName(JobsConstants.HistoryTeam)]
    public string? Team { get; set; }

    [JsonPropertyName(JobsConstants.HistoryDivision)]
    public string? Division { get; set; }

    [JsonPropertyName(JobsConstants.HistoryPosition)]
    public string? Position { get; set; }

    [JsonPropertyName(JobsConstants.Trophies)]
    public int? Trophies { get; set; }

    [JsonPropertyName(JobsConstants.Awards)]
    public int? Awards { get; set; }
}
