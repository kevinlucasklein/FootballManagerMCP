using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

internal sealed class BridgeOddsDto
{
    public int? HomePercentage { get; set; }
    public int? DrawPercentage { get; set; }
    public int? AwayPercentage { get; set; }
}
