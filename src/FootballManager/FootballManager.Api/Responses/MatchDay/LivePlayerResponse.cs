namespace FootballManager.Api.Responses.MatchDay;

public class LivePlayerResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Null on the bench or once off.</summary>
    public string? Position { get; set; }

    public bool OnPitch { get; set; }
    public int? CameOnMinute { get; set; }
    public int? WentOffMinute { get; set; }
    public int? Condition { get; set; }
    public string? ConditionText { get; set; }
    public double? Rating { get; set; }
    public int? Sharpness { get; set; }
    public int? Morale { get; set; }
    public string? BodyLanguage { get; set; }
    public string? Performance { get; set; }

    // Sent only when true.
    public bool? YellowCard { get; set; }
    public bool? RedCard { get; set; }
    public bool? Injured { get; set; }

    public Dictionary<string, double>? Stats { get; set; }
    public PitchSpotResponse? InPossession { get; set; }
    public PitchSpotResponse? OutOfPossession { get; set; }
}
