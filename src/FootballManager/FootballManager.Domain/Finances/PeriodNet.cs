namespace FootballManager.Domain.Finances;

/// <summary>A run of months: how many, their income, spending and net, and the net of an average month.</summary>
public sealed record PeriodNet(int Months, long Income, long Expenditure, long Net, long AverageNet);
