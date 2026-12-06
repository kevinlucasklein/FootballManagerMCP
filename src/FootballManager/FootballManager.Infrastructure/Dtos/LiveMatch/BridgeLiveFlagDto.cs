using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>Whether the user's team is playing its match now.</summary>
internal sealed class BridgeLiveFlagDto
{
    [JsonPropertyName(LiveMatchConstants.IsLive)]
    public bool? IsLive { get; set; }
}
