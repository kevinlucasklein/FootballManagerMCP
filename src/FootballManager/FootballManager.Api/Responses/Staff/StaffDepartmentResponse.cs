namespace FootballManager.Api.Responses.Staff;

public class StaffDepartmentResponse
{
    public required string Name { get; set; }
    public int Filled { get; set; }
    public int Allowed { get; set; }
    public string? Vacancies { get; set; }
    public string? BoardView { get; set; }
    public List<StaffRoleResponse> Roles { get; set; } = [];
}
