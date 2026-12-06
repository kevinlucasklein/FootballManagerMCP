using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>One side's team numbers, by the game's names.</summary>
internal sealed class BridgeTeamStatsDto
{
    [JsonPropertyName(LiveMatchConstants.TeamStats)]
    public Dictionary<string, JsonElement>? Stats { get; set; }
}
