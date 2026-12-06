using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>The user's tactic in the match and what he has left.</summary>
internal sealed class BridgeLiveTacticDto
{
    [JsonPropertyName(LiveMatchConstants.TacticName)]
    public string? Name { get; set; }

    [JsonPropertyName(LiveMatchConstants.Mentality)]
    public string? Mentality { get; set; }

    [JsonPropertyName(LiveMatchConstants.Effectiveness)]
    public BridgeRangeDto? Effectiveness { get; set; }

    [JsonPropertyName(LiveMatchConstants.SubsRemaining)]
    public int? SubsRemaining { get; set; }

    [JsonPropertyName(LiveMatchConstants.StoppagesRemaining)]
    public int? StoppagesRemaining { get; set; }

    [JsonPropertyName(LiveMatchConstants.OppositionSuggestions)]
    public List<BridgeFeedbackDto>? OppositionSuggestions { get; set; }
}
