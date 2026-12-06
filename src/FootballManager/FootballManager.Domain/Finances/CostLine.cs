namespace FootballManager.Domain.Finances;

/// <summary>A line of a month's income or spending: its amount, its share of the month's total, and for spending
/// whether it's the user's lever (wages, bonuses, staff, youth, scouting) or fixed.</summary>
public sealed record CostLine(string Name, long Amount, int SharePercent, bool? Lever);
