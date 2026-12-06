using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>One event of the dugout timeline: the assistant's words, the change he proposes, and when.</summary>
internal sealed class BridgeDugoutEventDto
{
    public string? Text { get; set; }
    public string? Description { get; set; }
    public BridgeDugoutEventValueDto? PropertyValue { get; set; }
}
