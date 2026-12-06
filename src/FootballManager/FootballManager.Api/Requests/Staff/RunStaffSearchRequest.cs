using FootballManager.Domain.Staff;

namespace FootballManager.Api.Requests.Staff;

/// <summary>A staff search: it replaces the search's role, employment and reputation rules; what isn't given is switched off.</summary>
public class RunStaffSearchRequest
{
    public StaffSearchRole? Role { get; set; }

    /// <summary>Only people out of work.</summary>
    public bool OutOfWorkOnly { get; set; }

    public StaffReputation? MinReputation { get; set; }
}
