namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>
/// A value the game writes for display beside its exact figure: a breakdown line ("Gate Receipts", "$8.2K", 6089) or
/// the financial status ("Okay").
/// </summary>
internal sealed class BridgeFinanceValueDto
{
    public string? Name { get; set; }
    public string? DisplayValue { get; set; }

    /// <summary>The exact figure, in the game's own currency.</summary>
    public long? PropertyValue { get; set; }
}
