namespace FootballManager.Api.Responses.Jobs;

public class ManagerCareerEntryResponse
{
    public string? Season { get; set; }
    public string? Team { get; set; }
    public string? Division { get; set; }
    public string? Position { get; set; }

    /// <summary>Only sent when above zero.</summary>
    public int? Trophies { get; set; }
    public int? Awards { get; set; }
}
