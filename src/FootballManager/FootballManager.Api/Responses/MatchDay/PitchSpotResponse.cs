namespace FootballManager.Api.Responses.MatchDay;

/// <summary>UpPitch 0 own goal line to 100 the opponent's; Across -100 own left touchline to 100 own right.</summary>
public class PitchSpotResponse
{
    public int UpPitch { get; set; }
    public int Across { get; set; }
}
