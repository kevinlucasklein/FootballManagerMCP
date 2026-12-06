using FootballManager.Domain.Tactics;

namespace FootballManager.Api.Responses.Tactics;

public class CallUpCandidateResponse
{
    public int PlayerId { get; set; }
    public required string Name { get; set; }
    public string? Team { get; set; }
    public required string Slot { get; set; }
    public required string Role { get; set; }

    /// <summary>0-20, the game's stars, on the first team's scale.</summary>
    public required string Rating { get; set; }

    public CallUpVerdict Verdict { get; set; }
    public RivalRatingResponse? Starter { get; set; }
    public RivalRatingResponse? Cover { get; set; }
}
