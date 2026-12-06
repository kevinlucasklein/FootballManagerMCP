namespace FootballManager.Domain.MatchDay;

/// <summary>What needs the manager's attention in the live match, most pressing first.</summary>
public class MatchAlerts
{
    public string? Period { get; set; }
    public int? Minute { get; set; }

    /// <summary>E.g. "Caersws 1-0 Cardiff Draconians".</summary>
    public string? Score { get; set; }

    public int? SubsRemaining { get; set; }
    public List<MatchAlert> Alerts { get; set; } = [];
}
