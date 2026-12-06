namespace FootballManager.Api.Requests.MatchDay;

/// <summary>Which players of each team to send: all (the bench included), those on the pitch, or none.</summary>
public enum LiveMatchPlayers
{
    All,
    Pitch,
    None
}
