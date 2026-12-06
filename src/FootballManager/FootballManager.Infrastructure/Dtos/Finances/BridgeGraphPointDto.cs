namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A point of a finances graph: a date and the amount then (the balance, or a month's income...), in the game's own currency.</summary>
internal sealed class BridgeGraphPointDto
{
    public string? GraphPointX { get; set; }
    public long? GraphPointY { get; set; }
}
