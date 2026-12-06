namespace FootballManager.Domain.Finances;

/// <summary>The club's debts and loans overall, as the game writes the amounts.</summary>
public class Debts
{
    public string? Remaining { get; set; }
    public string? PayablePerMonth { get; set; }
    public string? Interest { get; set; }
}
