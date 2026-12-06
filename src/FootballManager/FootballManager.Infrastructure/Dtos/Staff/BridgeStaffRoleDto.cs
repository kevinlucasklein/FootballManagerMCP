namespace FootballManager.Infrastructure.Dtos.Staff;

/// <summary>A role of a staff team, with how many the board allows (MaxValue; 0 for one it doesn't).</summary>
internal sealed class BridgeStaffRoleDto
{
    public string? JobString { get; set; }
    public int? Count { get; set; }
    public int? MaxValue { get; set; }
}
