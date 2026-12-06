namespace FootballManager.Api.Responses.MatchDay;

public class MatchAlertsResponse
{
    public string? Period { get; set; }
    public int? Minute { get; set; }
    public string? Score { get; set; }
    public int? SubsRemaining { get; set; }
    public List<MatchAlertResponse> Alerts { get; set; } = [];
}
