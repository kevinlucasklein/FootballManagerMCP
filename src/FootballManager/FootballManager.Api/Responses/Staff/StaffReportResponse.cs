namespace FootballManager.Api.Responses.Staff;

public class StaffReportResponse
{
    public required string Club { get; set; }
    public List<StaffDepartmentResponse> Departments { get; set; } = [];

    /// <summary>The members of staff listed here.</summary>
    public int Count { get; set; }

    public List<StaffMemberResponse> Staff { get; set; } = [];
}
