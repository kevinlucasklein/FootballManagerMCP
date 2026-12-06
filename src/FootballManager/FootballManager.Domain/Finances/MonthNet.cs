namespace FootballManager.Domain.Finances;

/// <summary>One month's net, by its first day ("2027-08-01").</summary>
public sealed record MonthNet(string Month, long Net);
