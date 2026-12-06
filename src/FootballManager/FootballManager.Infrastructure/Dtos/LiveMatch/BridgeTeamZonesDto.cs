using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

internal sealed class BridgeTeamZonesDto
{
    public int? DefensiveThirdPossession { get; set; }
    public int? MiddleThirdPossession { get; set; }
    public int? FinalThirdPossession { get; set; }
}
