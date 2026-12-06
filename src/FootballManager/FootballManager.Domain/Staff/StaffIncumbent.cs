namespace FootballManager.Domain.Staff;

/// <summary>Someone on the user's staff in the job searched for, rated the same way as the candidates.</summary>
public class StaffIncumbent
{
    public string Name { get; set; } = string.Empty;
    public string? Job { get; set; }
    public string? Wage { get; set; }
    public Dictionary<string, int> KeyAttributes { get; set; } = [];
    public decimal? KeyScore { get; set; }
}
