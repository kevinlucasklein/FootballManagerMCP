namespace FootballManager.Api.Responses.Tactics;

public class CallUpsResponse
{
    public string? Tactic { get; set; }
    public bool InPossession { get; set; }
    public List<CallUpCandidateResponse> Candidates { get; set; } = [];
    public List<string> SlotsChecked { get; set; } = [];
}
