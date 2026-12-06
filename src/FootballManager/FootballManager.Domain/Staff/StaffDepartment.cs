namespace FootballManager.Domain.Staff;

/// <summary>A team of the club's staff (coaching, medical, recruitment) against what the board allows.</summary>
public class StaffDepartment
{
    public string Name { get; set; } = string.Empty;
    public int Filled { get; set; }

    /// <summary>How many the board allows.</summary>
    public int Allowed { get; set; }

    /// <summary>The game's summary of its gaps, e.g. "1 vacant role (Head Physio)".</summary>
    public string? Vacancies { get; set; }

    /// <summary>What the board thinks of its size, as the game words it.</summary>
    public string? BoardView { get; set; }

    /// <summary>The roles the board allows, with how many are filled.</summary>
    public List<StaffRole> Roles { get; set; } = [];
}
