namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A sponsorship deal: its value per season as written in the display currency, its whole value in the game's own.</summary>
internal sealed class BridgeSponsorshipDto
{
    public string? Name { get; set; }
    public string? SponsorshipValuePerSeason { get; set; }

    /// <summary>The whole deal's value, in the game's own currency.</summary>
    public long? PropertyValue { get; set; }

    public string? Duration { get; set; }
    public string? EndDate { get; set; }
}
