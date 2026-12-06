using FootballManager.Domain.MatchDay;

namespace FootballManager.Api.Responses.MatchDay;

public class MatchAlertResponse
{
    public AlertKind Kind { get; set; }
    public AlertSide Side { get; set; }
    public required string Text { get; set; }
    public int? PlayerId { get; set; }
    public string? Player { get; set; }
}
