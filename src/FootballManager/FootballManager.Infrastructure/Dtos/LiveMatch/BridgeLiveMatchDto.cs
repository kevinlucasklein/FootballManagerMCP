using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>The match record's summary: clock, score, teams, weather, odds, the assistant and the table.</summary>
internal sealed class BridgeLiveMatchDto
{
    [JsonPropertyName(LiveMatchConstants.Period)]
    public string? Period { get; set; }

    [JsonPropertyName(LiveMatchConstants.Clock)]
    public string? Clock { get; set; }

    [JsonPropertyName(LiveMatchConstants.AddedTime)]
    public int? AddedTime { get; set; }

    [JsonPropertyName(LiveMatchConstants.IsExtraTime)]
    public bool? IsExtraTime { get; set; }

    [JsonPropertyName(LiveMatchConstants.HomeScore)]
    public string? HomeScore { get; set; }

    [JsonPropertyName(LiveMatchConstants.AwayScore)]
    public string? AwayScore { get; set; }

    [JsonPropertyName(LiveMatchConstants.HomeName)]
    public string? HomeName { get; set; }

    [JsonPropertyName(LiveMatchConstants.AwayName)]
    public string? AwayName { get; set; }

    [JsonPropertyName(LiveMatchConstants.UserIsHome)]
    public bool? UserIsHome { get; set; }

    [JsonPropertyName(LiveMatchConstants.Competition)]
    public string? Competition { get; set; }

    [JsonPropertyName(LiveMatchConstants.Weather)]
    public string? Weather { get; set; }

    [JsonPropertyName(LiveMatchConstants.Odds)]
    public BridgeOddsDto? Odds { get; set; }

    [JsonPropertyName(LiveMatchConstants.Commentary)]
    public string? Commentary { get; set; }

    [JsonPropertyName(LiveMatchConstants.AssistantAdvice)]
    public List<BridgeDugoutEventDto>? AssistantAdvice { get; set; }

    [JsonPropertyName(LiveMatchConstants.ActionZones)]
    public BridgeActionZonesDto? ActionZones { get; set; }

    [JsonPropertyName(LiveMatchConstants.Standing)]
    public BridgeLeagueRowDto? Standing { get; set; }
}
