namespace FootballManager.Domain.MatchDay;

/// <summary>A team's row in the league table.</summary>
public sealed record LeagueStanding(
    int? Position, int? Played, int? Won, int? Drawn, int? Lost, int? GoalsFor, int? GoalsAgainst, int? Points);
