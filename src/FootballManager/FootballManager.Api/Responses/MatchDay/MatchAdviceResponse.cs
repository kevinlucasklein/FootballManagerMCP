namespace FootballManager.Api.Responses.MatchDay;

public class MatchAdviceResponse
{
    public int? Minute { get; set; }
    public required string Text { get; set; }
    public string? Change { get; set; }
}
