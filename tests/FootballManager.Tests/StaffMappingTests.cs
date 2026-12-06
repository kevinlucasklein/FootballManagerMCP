using FootballManager.Domain.Staff;
using FootballManager.Infrastructure.Dtos.Staff;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Tests;

public class StaffMappingTests
{
    private readonly TypeAdapterConfig _config = new();

    public StaffMappingTests()
    {
        new MappingConfig().Register(_config);
    }

    [Fact]
    public void A_department_keeps_only_the_roles_the_board_allows_with_its_gaps_and_view()
    {
        var department = new BridgeStaffDepartmentDto
        {
            Description = "Medical Team",
            Count = 1,
            MaxValue = 2,
            LongString = "1 vacant role (Head Physio)",
            StaffSubGroupCountFeedbackString = "The board feel that the medical team is in need of a Head Physio.",
            StaffSubGroupJobsData =
            [
                new BridgeStaffRoleDto { JobString = "Head Physio", Count = 0, MaxValue = 1 },
                new BridgeStaffRoleDto { JobString = "Chief Doctor", Count = 0, MaxValue = 0 },
                new BridgeStaffRoleDto { JobString = "Physio", Count = 1, MaxValue = 1 }
            ]
        }.Adapt<StaffDepartment>(_config);

        Assert.Equal("Medical Team", department.Name);
        Assert.Equal(1, department.Filled);
        Assert.Equal(2, department.Allowed);
        Assert.Equal("1 vacant role (Head Physio)", department.Vacancies);
        Assert.Contains("Head Physio", department.BoardView);
        Assert.Equal(["Head Physio", "Physio"], department.Roles.Select(role => role.Role));
    }

    [Fact]
    public void A_member_of_staff_reads_with_his_job()
    {
        var member = new BridgeStaffMemberDto
        {
            Id = 2000487773, Name = "Brett McBride", Age = 45, Job = "Assistant Coach", Personality = "Balanced"
        }.Adapt<StaffMember>(_config);

        Assert.Equal(2000487773, member.Id);
        Assert.Equal("Assistant Coach", member.Job);
        Assert.False(member.IsUser);
    }
}
