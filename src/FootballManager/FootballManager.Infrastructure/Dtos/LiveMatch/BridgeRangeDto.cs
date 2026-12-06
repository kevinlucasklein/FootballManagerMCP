using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

internal sealed class BridgeRangeDto
{
    public int? MinValue { get; set; }
    public int? MaxValue { get; set; }
}
