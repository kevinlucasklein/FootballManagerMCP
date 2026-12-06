namespace FootballManager.Domain.Jobs;

/// <summary>A season of the manager's career at one club or nation, as his history screen lists it.</summary>
public class ManagerCareerEntry
{
    /// <summary>"2026/27", or "2027" for a calendar-year season or a national team.</summary>
    public string? Season { get; set; }

    public string? Team { get; set; }
    public string? Division { get; set; }

    /// <summary>The league finish, e.g. "8th"; none while the season runs or for a national team.</summary>
    public string? Position { get; set; }

    public int Trophies { get; set; }
    public int Awards { get; set; }
}
