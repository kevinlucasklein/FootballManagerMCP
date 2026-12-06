namespace FootballManager.Api.Responses.Staff;

public class StaffSearchChangeResponse
{
    public bool Applied { get; set; }

    /// <summary>What the search held: a run replaces it.</summary>
    public required StaffSearchFiltersResponse Before { get; set; }

    public required StaffSearchPlanResponse Planned { get; set; }

    /// <summary>What the search holds once run.</summary>
    public StaffSearchFiltersResponse? After { get; set; }

    /// <summary>How many people it found, once run.</summary>
    public int? Total { get; set; }

    public List<string> Notes { get; set; } = [];
}
