using FootballManager.Domain.Staff;

namespace FootballManager.Api.Responses.Staff;

public class StaffSearchFiltersResponse
{
    public StaffSearchRole? Role { get; set; }

    /// <summary>As the game writes it, e.g. "Physio".</summary>
    public string? RoleName { get; set; }

    public bool OutOfWorkOnly { get; set; }

    /// <summary>The employment setting when it isn't out of work ("By Club", "By Nation").</summary>
    public string? Employment { get; set; }

    public StaffReputation? MinReputation { get; set; }

    /// <summary>Conditions set in the game's filter editor these fields don't show.</summary>
    public int OtherConditions { get; set; }
}
