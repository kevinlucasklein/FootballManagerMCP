using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.StaffSearch;

/// <summary>A person the staff search found; his attributes come with the rest, by the game's property names.</summary>
internal sealed class BridgeStaffCandidateDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(GameConstants.Age)]
    public int? Age { get; set; }

    [JsonPropertyName(StaffConstants.Job)]
    public string? Job { get; set; }

    [JsonPropertyName(StaffSearchConstants.Club)]
    public string? Club { get; set; }

    [JsonPropertyName(StaffSearchConstants.IsUnemployed)]
    public bool? IsUnemployed { get; set; }

    [JsonPropertyName(StaffSearchConstants.Reputation)]
    public int? Reputation { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement> Attributes { get; set; } = [];
}
