using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>A player's state in the match: condition, rating, mood and whether he came on or went off.</summary>
internal sealed class BridgeLivePlayerStateDto
{
    [JsonPropertyName(LiveMatchConstants.StateId)]
    public int? Id { get; set; }

    [JsonPropertyName(LiveMatchConstants.Condition)]
    public int? Condition { get; set; }

    [JsonPropertyName(LiveMatchConstants.ConditionText)]
    public string? ConditionText { get; set; }

    [JsonPropertyName(LiveMatchConstants.Rating)]
    public double? Rating { get; set; }

    [JsonPropertyName(LiveMatchConstants.Sharpness)]
    public int? Sharpness { get; set; }

    [JsonPropertyName(LiveMatchConstants.Morale)]
    public int? Morale { get; set; }

    [JsonPropertyName(LiveMatchConstants.BodyLanguage)]
    public string? BodyLanguage { get; set; }

    [JsonPropertyName(LiveMatchConstants.Performance)]
    public string? Performance { get; set; }

    [JsonPropertyName(LiveMatchConstants.Injury)]
    public int? Injury { get; set; }

    [JsonPropertyName(LiveMatchConstants.CameOn)]
    public int? CameOn { get; set; }

    [JsonPropertyName(LiveMatchConstants.CameOff)]
    public int? CameOff { get; set; }
}
