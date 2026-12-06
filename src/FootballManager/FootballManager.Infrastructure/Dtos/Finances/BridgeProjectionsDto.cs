namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A board forecast (the balance, turnover, profit...): this season and the two after.</summary>
internal sealed class BridgeProjectionsDto
{
    public BridgeProjectionDto? ProjectionEndOfSeasonOne { get; set; }
    public BridgeProjectionDto? ProjectionEndOfSeasonTwo { get; set; }
    public BridgeProjectionDto? ProjectionEndOfSeasonThree { get; set; }
}
