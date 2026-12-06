using System.Text.Json;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Players;
using FootballManager.Domain.Staff;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Competitions;
using FootballManager.Infrastructure.Dtos.Jobs;
using FootballManager.Infrastructure.Dtos.Staff;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the user's club's staff through the plugin: each department's summary, and each member of staff one at a time
// (his details, his contract and his attributes, read side by side).
internal sealed class StaffBridgeClient(GameBridge bridge) : IStaffGameClient
{
    public async Task<StaffReport?> GetStaffAsync(CancellationToken cancellationToken = default)
    {
        var club = bridge.GetRecordAsync<BridgeManagerDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().Props([JobsConstants.Club]), cancellationToken);
        var user = bridge.GetRecordAsync<BridgeStaffMemberDto>(
            BridgeQuery.FromHuman().Props([GameConstants.UniqueId]), cancellationToken);
        var overview = bridge.GetRecordAsync<Dictionary<string, JsonElement>>(
            BridgeQuery.FromHuman().Base(StaffConstants.Team).WithHumanAndTeam()
                .Props([StaffConstants.Count, .. StaffConstants.Departments]),
            cancellationToken);

        await Task.WhenAll(club, user, overview);

        if (string.IsNullOrWhiteSpace((await club).Values.Club))
        {
            return null;
        }

        var values = (await overview).Values;
        var count = values.TryGetValue(StaffConstants.Count, out var total) && total.ValueKind == JsonValueKind.Number ? total.GetInt32() : 0;

        var members = await Task.WhenAll(Enumerable.Range(0, count).Select(index => MemberAsync(index, cancellationToken)));
        var userId = (await user).Values.Id;

        foreach (var member in members)
        {
            member.IsUser = member.Id == userId;

            // The game rates the user's own manager a flat 10 for knowledge his profile never shows: not a rating.
            if (member.IsUser)
            {
                member.Attributes.Remove(StaffConstants.UserHiddenGroup);
            }
        }

        return new StaffReport
        {
            Club = (await club).Values.Club!,
            Departments = StaffConstants.Departments
                .Where(department => values.TryGetValue(department, out var value) && value.ValueKind == JsonValueKind.Object)
                .Select(department => values[department].Deserialize<BridgeStaffDepartmentDto>()!.Adapt<StaffDepartment>())
                .ToList(),
            Staff = members.Where(member => member.Id != 0).ToList()
        };
    }

    private async Task<StaffMember> MemberAsync(int index, CancellationToken cancellationToken)
    {
        var path = StaffConstants.Member(index);
        var on = () => BridgeQuery.FromHuman().Base(path).WithHumanAndTeam();

        var details = bridge.GetRecordAsync<BridgeStaffMemberDto>(on().Props(StaffConstants.MemberProperties), cancellationToken);
        var contract = bridge.GetRecordAsync<BridgePlayerContractDto>(on().Props(CompetitionConstants.ContractProperties), cancellationToken);
        var attributes = bridge.GetRecordAsync<Dictionary<string, int?>>(
            on().Props(StaffConstants.Attributes.Select(attribute => attribute.Property)), cancellationToken);

        await Task.WhenAll(details, contract, attributes);

        var member = (await details).Values.Adapt<StaffMember>();
        member.Contract = (await contract).Values.Adapt<PlayerContract>();
        member.Attributes = Rated((await attributes).Values);
        return member;
    }

    // The attributes the game rates him on (1 to 20), by group and in the profile's order.
    private static Dictionary<string, Dictionary<string, int>> Rated(Dictionary<string, int?> values)
    {
        return StaffConstants.Attributes
            .Where(attribute => values.TryGetValue(attribute.Property, out var value) && value is >= 1 and <= 20)
            .GroupBy(attribute => attribute.Group)
            .ToDictionary(
                group => group.Key,
                group => group.ToDictionary(attribute => attribute.Name, attribute => values[attribute.Property]!.Value));
    }
}
