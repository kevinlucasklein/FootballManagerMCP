namespace FootballManager.Domain.Staff;

/// <summary>The staff search's results, best for the job first, beside the club's own staff in it.</summary>
public class StaffCandidates
{
    public StaffSearchFilters Filters { get; set; } = new();

    /// <summary>How many people the search found; more than are listed when it's cut short.</summary>
    public int Total { get; set; }

    /// <summary>The attributes the job is judged on; empty when no role is searched for.</summary>
    public List<string> KeyAttributes { get; set; } = [];

    /// <summary>The user's staff in the job, best first; empty when it's vacant.</summary>
    public List<StaffIncumbent> Current { get; set; } = [];

    /// <summary>
    /// What the club's best in the job is paid, as the game writes it: a better candidate is worth up to it, one about
    /// as good only for less. Null when the job is vacant.
    /// </summary>
    public string? WageToBeat { get; set; }

    public List<StaffCandidate> Candidates { get; set; } = [];
}
