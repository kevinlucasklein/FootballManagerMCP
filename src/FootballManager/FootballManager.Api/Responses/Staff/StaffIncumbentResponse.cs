namespace FootballManager.Api.Responses.Staff;

public class StaffIncumbentResponse
{
    public required string Name { get; set; }
    public string? Job { get; set; }
    public string? Wage { get; set; }
    public Dictionary<string, int> KeyAttributes { get; set; } = [];
    public decimal? KeyScore { get; set; }
}
