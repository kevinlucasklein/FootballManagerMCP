namespace FootballManager.Api.Responses.Staff;

public class StaffCandidatesResponse
{
    public required StaffSearchFiltersResponse Filters { get; set; }

    /// <summary>How many people the search found.</summary>
    public int Total { get; set; }

    /// <summary>The attributes the job is judged on.</summary>
    public List<string> KeyAttributes { get; set; } = [];

    /// <summary>The club's own staff in the job, best first; empty when it's vacant.</summary>
    public List<StaffIncumbentResponse> Current { get; set; } = [];

    /// <summary>What the club's best in the job is paid: the price a candidate is judged against.</summary>
    public string? WageToBeat { get; set; }

    /// <summary>Best for the job first.</summary>
    public List<StaffCandidateResponse> Candidates { get; set; } = [];
}
