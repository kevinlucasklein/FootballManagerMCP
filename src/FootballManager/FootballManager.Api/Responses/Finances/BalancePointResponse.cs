namespace FootballManager.Api.Responses.Finances;

public class BalancePointResponse
{
    public required string When { get; set; }
    public long? Balance { get; set; }
}
