namespace FootballManager.Api.Responses.Staff;

public class StaffCandidateResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }
    public string? Job { get; set; }

    /// <summary>Null when out of work.</summary>
    public string? Club { get; set; }

    public bool IsOutOfWork { get; set; }

    /// <summary>The game's figure: higher is better known, and dearer.</summary>
    public int? Reputation { get; set; }

    public Dictionary<string, int> KeyAttributes { get; set; } = [];

    /// <summary>The average of the key attributes.</summary>
    public decimal? KeyScore { get; set; }

    /// <summary>Better than the best the club has in the job (true when it's vacant).</summary>
    public bool? BetterThanCurrent { get; set; }

    /// <summary>Worth it up to what the club's best in the job is paid (better), only for less (about as good), or filling a vacancy.</summary>
    public string? Advice { get; set; }

    public Dictionary<string, Dictionary<string, int>>? Attributes { get; set; }
}
