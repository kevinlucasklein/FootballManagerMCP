namespace FootballManager.Infrastructure.Dtos.Staff;

/// <summary>A staff team's summary, as the staff overview binds it.</summary>
internal sealed class BridgeStaffDepartmentDto
{
    public string? Description { get; set; }
    public int? Count { get; set; }
    public int? MaxValue { get; set; }
    public string? LongString { get; set; }
    public string? StaffSubGroupCountFeedbackString { get; set; }
    public List<BridgeStaffRoleDto>? StaffSubGroupJobsData { get; set; }
}
