namespace FootballManager.Api.Responses.MatchDay;

public class LiveTeamResponse
{
    public required string Name { get; set; }
    public bool IsHome { get; set; }
    public int? Goals { get; set; }
    public string? Shape { get; set; }
    public Dictionary<string, double> Stats { get; set; } = [];
    public ActionZonesResponse? ActionZones { get; set; }
    public List<LivePlayerResponse> Players { get; set; } = [];
}
