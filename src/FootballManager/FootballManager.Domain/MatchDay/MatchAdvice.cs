namespace FootballManager.Domain.MatchDay;

/// <summary>One piece of the assistant's advice during the match.</summary>
public sealed record MatchAdvice(int? Minute, string Text, string? Change);
