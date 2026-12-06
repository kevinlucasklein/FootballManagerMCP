namespace FootballManager.Api.Responses.Players;

public class SquadResponse
{
    public required string TeamName { get; set; }

    /// <summary>FirstTeam or Youth.</summary>
    public FootballManager.Domain.Players.SquadTeam Team { get; set; }

    /// <summary>For the youth teams, the teams read.</summary>
    public List<string>? Teams { get; set; }
    public bool HiddenDataMasked { get; set; }
    public List<PlayerResponse> Players { get; set; } = [];
}
