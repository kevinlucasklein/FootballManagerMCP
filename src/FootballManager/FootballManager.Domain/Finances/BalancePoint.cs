namespace FootballManager.Domain.Finances;

/// <summary>The club's balance at a point in time.</summary>
public class BalancePoint
{
    /// <summary>"2027-08-01" for a month, or "End of 2027 season" for a projection.</summary>
    public string When { get; set; } = string.Empty;

    public long? Balance { get; set; }
}
