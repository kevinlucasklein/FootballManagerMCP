using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

internal sealed class BridgeDugoutEventValueDto
{
    public int? AnalysisFeedbackMinute { get; set; }
}
