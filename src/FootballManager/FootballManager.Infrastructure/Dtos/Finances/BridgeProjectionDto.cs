namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>One season's forecast ("End of 2027/28 season", season "2027/28"), in the game's own currency.</summary>
internal sealed class BridgeProjectionDto
{
    public string? Title { get; set; }
    public string? ThisSeason { get; set; }
    public long? PropertyValue { get; set; }
}
