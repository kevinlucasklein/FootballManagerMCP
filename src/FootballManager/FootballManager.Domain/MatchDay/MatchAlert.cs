namespace FootballManager.Domain.MatchDay;

/// <summary>One thing to act on or watch, with the evidence in its text.</summary>
public sealed record MatchAlert(AlertKind Kind, AlertSide Side, string Text, int? PlayerId = null, string? Player = null);
