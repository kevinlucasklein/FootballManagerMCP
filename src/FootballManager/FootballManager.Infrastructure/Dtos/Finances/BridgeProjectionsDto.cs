namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>The board's balance forecast: the end of this season and the two after.</summary>
internal sealed class BridgeProjectionsDto
{
    public BridgeProjectionDto? ProjectionEndOfSeasonOne { get; set; }
    public BridgeProjectionDto? ProjectionEndOfSeasonTwo { get; set; }
    public BridgeProjectionDto? ProjectionEndOfSeasonThree { get; set; }
}
