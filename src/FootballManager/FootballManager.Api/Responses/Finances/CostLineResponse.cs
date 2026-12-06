namespace FootballManager.Api.Responses.Finances;

public class CostLineResponse
{
    public required string Name { get; set; }
    public long Amount { get; set; }
    public int SharePercent { get; set; }

    /// <summary>Spending only: true for the user's levers (wages, bonuses, staff, youth, scouting), false for fixed costs.</summary>
    public bool? Lever { get; set; }
}
