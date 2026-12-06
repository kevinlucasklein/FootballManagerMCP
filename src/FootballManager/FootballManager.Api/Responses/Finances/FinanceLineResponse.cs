namespace FootballManager.Api.Responses.Finances;

public class FinanceLineResponse
{
    public required string Name { get; set; }

    /// <summary>As the game writes it, e.g. "$8.2K".</summary>
    public string? Amount { get; set; }

    /// <summary>Exact, in the display currency.</summary>
    public long? Value { get; set; }
}
