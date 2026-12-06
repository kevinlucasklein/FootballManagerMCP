namespace FootballManager.Domain.MatchDay;

/// <summary>The pre-match odds, in percent.</summary>
public sealed record MatchOdds(int? HomeWin, int? Draw, int? AwayWin);
