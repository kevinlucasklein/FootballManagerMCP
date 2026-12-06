namespace FootballManager.Api.Responses.Finances;

public class MonthTotalsResponse
{
    /// <summary>The month's first day, e.g. "2027-08-01".</summary>
    public required string Month { get; set; }

    public long? Income { get; set; }
    public long? Expenditure { get; set; }

    /// <summary>Player salaries only: not staff salaries or bonuses.</summary>
    public long? PlayerSalaries { get; set; }

    public long? Net { get; set; }
}
