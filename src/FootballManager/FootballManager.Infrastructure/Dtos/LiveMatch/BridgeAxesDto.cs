using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

internal sealed class BridgeAxesDto
{
    public double? XaxisData { get; set; }
    public double? YaxisData { get; set; }
}
