namespace FootballManager.Domain.MatchDay;

/// <summary>A side's share of the ball by third of the pitch, from its own view (percent of the match).</summary>
public sealed record ActionZones(int? DefensiveThird, int? MiddleThird, int? FinalThird);
