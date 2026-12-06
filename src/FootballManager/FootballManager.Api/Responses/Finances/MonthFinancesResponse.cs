namespace FootballManager.Api.Responses.Finances;

public class MonthFinancesResponse
{
    public long? Income { get; set; }
    public long? Expenditure { get; set; }

    /// <summary>Income less expenditure; negative when the month lost money.</summary>
    public long? Net { get; set; }

    /// <summary>Lines with nothing in them are left out.</summary>
    public List<FinanceLineResponse> IncomeLines { get; set; } = [];
    public List<FinanceLineResponse> ExpenditureLines { get; set; } = [];
}
