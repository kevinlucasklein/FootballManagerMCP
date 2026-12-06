namespace FootballManager.Domain.Finances;

/// <summary>The basic wages of the players of one squad status (e.g. "Regular Starter"), over the period the game
/// writes wages in (per year at Caersws: "$3.8K" beside contracts of "$3.5K p/a").</summary>
public class SquadStatusWages
{
    public string Status { get; set; } = string.Empty;
    public int Players { get; set; }
    public string? Average { get; set; }
    public string? Highest { get; set; }

    /// <summary>The most the game advises paying a player of this status.</summary>
    public string? AdvisedMaximum { get; set; }

    /// <summary>Someone of this status is paid above the advised maximum.</summary>
    public bool IsOverAdvised { get; set; }
}
