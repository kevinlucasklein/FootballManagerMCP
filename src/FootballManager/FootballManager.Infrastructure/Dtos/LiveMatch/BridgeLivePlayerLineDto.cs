using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>A player's line in the match for his side: position, cards, and his numbers by the game's names.</summary>
internal sealed class BridgeLivePlayerLineDto
{
    [JsonPropertyName(LiveMatchConstants.LineId)]
    public int? Id { get; set; }

    [JsonPropertyName(LiveMatchConstants.LineName)]
    public string? Name { get; set; }

    /// <summary>The position's mask; 0 on the bench.</summary>
    [JsonPropertyName(LiveMatchConstants.LinePosition)]
    public ulong? Position { get; set; }

    /// <summary>His slot in the selection; -1 on the bench.</summary>
    [JsonPropertyName(LiveMatchConstants.LineSelectionIndex)]
    public int? SelectionIndex { get; set; }

    [JsonPropertyName(LiveMatchConstants.LineYellowCard)]
    public bool? YellowCard { get; set; }

    [JsonPropertyName(LiveMatchConstants.LineRedCard)]
    public bool? RedCard { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement> Stats { get; set; } = [];
}
