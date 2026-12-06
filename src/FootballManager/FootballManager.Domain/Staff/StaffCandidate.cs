namespace FootballManager.Domain.Staff;

/// <summary>A person the staff search found, rated on what matters for the job searched for.</summary>
public class StaffCandidate
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }

    /// <summary>His job now, or the one he does when he works, e.g. "Physio".</summary>
    public string? Job { get; set; }

    /// <summary>His club; null when he's out of work.</summary>
    public string? Club { get; set; }

    public bool IsOutOfWork { get; set; }

    /// <summary>The game's reputation figure for him: higher is better known, and dearer.</summary>
    public int? Reputation { get; set; }

    /// <summary>The attributes that matter for the job, 1 to 20.</summary>
    public Dictionary<string, int> KeyAttributes { get; set; } = [];

    /// <summary>The average of the key attributes.</summary>
    public decimal? KeyScore { get; set; }

    /// <summary>His key score is above the best the club has in the job (always true when the job is empty).</summary>
    public bool? BetterThanCurrent { get; set; }

    /// <summary>
    /// What he's worth against the club's best in the job: better, and worth up to what that one is paid; about as
    /// good, and worth it only for less (a saving); or filling a vacant job. Null when he's neither.
    /// </summary>
    public string? Advice { get; set; }

    /// <summary>All his attributes, 1 to 20, by group, when asked for.</summary>
    public Dictionary<string, Dictionary<string, int>>? Attributes { get; set; }
}
