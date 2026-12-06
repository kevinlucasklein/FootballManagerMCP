namespace FootballManager.Domain.Finances;

/// <summary>
/// One month's income and expenditure, as the finances screen's month view shows them: totals, and each by line.
/// This month's are so far, up to today.
/// </summary>
public class MonthFinances
{
    public long? Income { get; set; }
    public long? Expenditure { get; set; }

    /// <summary>Income less expenditure; negative when the month lost money.</summary>
    public long? Net => Income is { } income && Expenditure is { } expenditure ? income - expenditure : null;

    public List<FinanceLine> IncomeLines { get; set; } = [];
    public List<FinanceLine> ExpenditureLines { get; set; } = [];
}
