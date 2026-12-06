using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>A player's average position in one phase, from his team's view.</summary>
internal sealed class BridgeAverageSpotDto
{
    [JsonPropertyName(LiveMatchConstants.SpotId)]
    public int? Id { get; set; }

    [JsonPropertyName(LiveMatchConstants.Spot)]
    public BridgeAxesDto? Spot { get; set; }
}
