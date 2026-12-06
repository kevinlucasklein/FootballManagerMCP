namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>One season's forecast balance ("End of 2027 season"), in the game's own currency.</summary>
internal sealed class BridgeProjectionDto
{
    public string? Title { get; set; }
    public long? PropertyValue { get; set; }
}
