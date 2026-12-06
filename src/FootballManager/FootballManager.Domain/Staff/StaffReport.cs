namespace FootballManager.Domain.Staff;

/// <summary>The user's club's backroom staff, as its staff screens show them.</summary>
public class StaffReport
{
    public string Club { get; set; } = string.Empty;

    /// <summary>The coaching, medical and recruitment teams: their size, the board's limit and its view.</summary>
    public List<StaffDepartment> Departments { get; set; } = [];

    /// <summary>Every member of staff, the user's manager included.</summary>
    public List<StaffMember> Staff { get; set; } = [];
}
