namespace FootballManager.Domain.Staff;

/// <summary>A role in a staff team, e.g. "Head Physio", with how many the board allows and how many are filled.</summary>
public class StaffRole
{
    public string Role { get; set; } = string.Empty;
    public int Filled { get; set; }
    public int Allowed { get; set; }
}
