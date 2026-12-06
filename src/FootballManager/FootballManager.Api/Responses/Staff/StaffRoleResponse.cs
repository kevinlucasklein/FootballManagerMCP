namespace FootballManager.Api.Responses.Staff;

public class StaffRoleResponse
{
    public required string Role { get; set; }
    public int Filled { get; set; }
    public int Allowed { get; set; }
}
