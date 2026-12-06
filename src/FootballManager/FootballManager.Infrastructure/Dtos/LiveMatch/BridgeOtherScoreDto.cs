using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

internal sealed class BridgeOtherScoreDto
{
    [JsonPropertyName(LiveMatchConstants.HomeName)]
    public string? HomeName { get; set; }

    [JsonPropertyName(LiveMatchConstants.AwayName)]
    public string? AwayName { get; set; }

    [JsonPropertyName(LiveMatchConstants.HomeScore)]
    public string? HomeScore { get; set; }

    [JsonPropertyName(LiveMatchConstants.AwayScore)]
    public string? AwayScore { get; set; }
}
