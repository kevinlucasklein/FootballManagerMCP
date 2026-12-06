namespace FootballManager.Api.Responses.Finances;

public class PeriodNetResponse
{
    public int Months { get; set; }
    public long Income { get; set; }
    public long Expenditure { get; set; }
    public long Net { get; set; }
    public long AverageNet { get; set; }
}
