namespace FootballManager.Domain.Staff;

/// <summary>A run of the staff search: what it held, what was asked, and, once run, what it holds and found.</summary>
public class StaffSearchChange
{
    public bool Applied { get; set; }
    public StaffSearchFilters Before { get; set; } = new();
    public StaffSearchCriteria Planned { get; set; } = new();
    public StaffSearchFilters? After { get; set; }

    /// <summary>How many people the search found.</summary>
    public int? Total { get; set; }

    /// <summary>Where the game holds something other than what was asked.</summary>
    public List<string> Notes { get; set; } = [];
}
