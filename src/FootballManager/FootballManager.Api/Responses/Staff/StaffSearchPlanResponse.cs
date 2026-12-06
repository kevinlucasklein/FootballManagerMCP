using FootballManager.Domain.Staff;

namespace FootballManager.Api.Responses.Staff;

public class StaffSearchPlanResponse
{
    public StaffSearchRole? Role { get; set; }
    public bool OutOfWorkOnly { get; set; }
    public StaffReputation? MinReputation { get; set; }
}
