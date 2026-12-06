using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

/// <summary>The action zones graph: each side's share of the ball by third, and the analysts' summary.</summary>
internal sealed class BridgeActionZonesDto
{
    public BridgeTeamZonesDto? HomeTeamActionZonesData { get; set; }
    public BridgeTeamZonesDto? AwayTeamActionZonesData { get; set; }
    public string? PerformanceSummary { get; set; }
}
