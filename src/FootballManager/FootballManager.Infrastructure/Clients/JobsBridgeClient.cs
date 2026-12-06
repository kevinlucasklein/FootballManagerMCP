using FootballManager.Application.Interfaces;
using System.Globalization;
using System.Text.Json;
using FootballManager.Domain.Jobs;
using FootballManager.Domain.Scouting;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Jobs;
using FootballManager.Infrastructure.Dtos.Scouting;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the user's manager and the jobs screen through the plugin: his profile, attributes and history, and every job
// the game lists as available to him.
internal sealed class JobsBridgeClient(GameBridge bridge) : IJobsGameClient
{
    public async Task<JobMarket> GetJobMarketAsync(CancellationToken cancellationToken = default)
    {
        var manager = bridge.GetRecordAsync<BridgeManagerDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().Props(JobsConstants.ManagerProperties), cancellationToken);
        var attributes = bridge.GetRecordAsync<Dictionary<string, int?>>(
            BridgeQuery.FromHuman().WithHumanAndTeam().Props(JobsConstants.Attributes.Select(attribute => attribute.Property)), cancellationToken);

        // A national team has no league or league position, and a season under way no finish.
        var history = bridge.GetListAsync<BridgeCareerEntryDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().List(JobsConstants.History).Props(JobsConstants.HistoryProperties),
            cancellationToken, gapsExpected: true);
        var jobs = bridge.GetListAsync<BridgeAvailableJobDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().List(JobsConstants.AvailableJobs).Props(JobsConstants.JobProperties),
            cancellationToken, gapsExpected: true);

        await Task.WhenAll(manager, attributes, history, jobs);
        var applied = await AppliedAsync((await manager).Values.Applied, (await jobs).Total, cancellationToken);

        var profile = (await manager).Values.Adapt<ManagerProfile>();
        profile.Attributes = Rated((await attributes).Values);
        profile.Career = (await history).Items.Select(entry => entry.Values).ToList().Adapt<List<ManagerCareerEntry>>();

        var page = await jobs;
        return new JobMarket
        {
            Manager = profile,
            Applied = (await manager).Values.Applied,
            TotalAvailable = page.Total ?? page.Count,
            Jobs = page.Items.Select(job => job.Values).ToList().Adapt<List<AvailableJob>>(),
            AppliedJobs = applied.Select(job => new AppliedJob { TeamId = job.TeamId, Team = job.Team }).ToList()
        };
    }

    public async Task<JobActionTarget?> FindJobActionAsync(int teamId, JobAction action, CancellationToken cancellationToken = default)
    {
        if (await LocateAsync(teamId, cancellationToken) is not { } job)
        {
            var applied = (await AppliedAsync(await GetAppliedCountAsync(cancellationToken), null, cancellationToken))
                .FirstOrDefault(application => application.TeamId == teamId);
            return applied.Team is null ? null : new JobActionTarget { TeamId = teamId, Team = applied.Team, AlreadyApplied = true };
        }

        var target = new JobActionTarget { TeamId = teamId, Team = job.Team };
        var path = TeamAt(job.Index);
        var actionId = JobsConstants.ActionIdOf(action);

        var offered = await bridge.GetRecordAsync<BridgeActionsDto>(
            BridgeQuery.FromGame().RefList(ScoutingConstants.Records, GameConstants.HumanRoot, path).WithHumanAndTeam()
                .Props([ScoutingConstants.Actions]),
            cancellationToken);

        if (offered.Values.Actions?.ContainsKey(ActionKey(actionId)) != true)
        {
            return target;
        }

        var menu = await bridge.GetRecordAsync<BridgeMenuDto>(OnAction(path, actionId).Props([ScoutingConstants.MenuItems]), cancellationToken);
        target.Entry = menu.Values.Items.Adapt<List<MenuEntry>>().FirstOrDefault();
        return target;
    }

    public async Task<bool> RunJobActionAsync(int teamId, JobAction action, CancellationToken cancellationToken = default)
    {
        // The list can move between reading it and acting on it: find the team again just before sending.
        if (await LocateAsync(teamId, cancellationToken) is not { } job)
        {
            return false;
        }

        await bridge.WriteAsync<JsonElement>(
            OnAction(TeamAt(job.Index), JobsConstants.ActionIdOf(action)).ToWrite("/native",
                ("event", ScoutingConstants.DoActionEvent),
                ("field", $"Data:@{ScoutingConstants.MenuItems}[0].ActionData"),
                ("template", "none")),
            cancellationToken);

        return true;
    }

    public async Task<int?> GetAppliedCountAsync(CancellationToken cancellationToken = default)
    {
        var manager = await bridge.GetRecordAsync<BridgeManagerDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().Props([JobsConstants.AppliedCount]), cancellationToken);
        return manager.Values.Applied;
    }

    // The jobs he has applied for: the head of the game's list of every job, which puts them first. Reading only as
    // many rows as applications and open jobs keeps it quick.
    private async Task<List<(int TeamId, string Team)>> AppliedAsync(int? appliedCount, int? availableCount, CancellationToken cancellationToken)
    {
        if (appliedCount is not > 0)
        {
            return [];
        }

        var rows = await bridge.GetListAsync<BridgeAvailableJobDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().List(JobsConstants.AllJobs)
                .Take(appliedCount.Value + (availableCount ?? 0))
                .Props([JobsConstants.TeamId, JobsConstants.Team]),
            cancellationToken, gapsExpected: true);

        return rows.Items
            .Where(row => row.Source?.Status == JobsConstants.AppliedStatus && row.Values.TeamId is not null)
            .Select(row => (row.Values.TeamId!.Value, row.Values.Team ?? string.Empty))
            .ToList();
    }

    // Where the team's job sits in the available list now, or null when it isn't listed.
    private async Task<(int Index, string Team)?> LocateAsync(int teamId, CancellationToken cancellationToken)
    {
        var jobs = await bridge.GetListAsync<BridgeAvailableJobDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().List(JobsConstants.AvailableJobs)
                .Props([JobsConstants.TeamId, JobsConstants.Team]),
            cancellationToken, gapsExpected: true);

        var index = jobs.Items.FindIndex(job => job.Values.TeamId == teamId);
        return index < 0 ? null : (index, jobs.Items[index].Values.Team ?? string.Empty);
    }

    private static string TeamAt(int index)
    {
        return $"{JobsConstants.AvailableJobs}[{index.ToString(CultureInfo.InvariantCulture)}].Team";
    }

    private static BridgeQuery OnAction(string teamPath, uint actionId)
    {
        return BridgeQuery.FromGame()
            .Base(ScoutingConstants.Action)
            .Context(ScoutingConstants.ActionId, actionId)
            .RefList(ScoutingConstants.Records, GameConstants.HumanRoot, teamPath)
            .WithHumanAndTeam();
    }

    private static string ActionKey(uint actionId)
    {
        return $"#{actionId.ToString(CultureInfo.InvariantCulture)}";
    }

    // Keeps the attributes the game answered (1 to 20), by the profile's names and in its order.
    private static Dictionary<string, int> Rated(Dictionary<string, int?> values)
    {
        return JobsConstants.Attributes
            .Where(attribute => values.TryGetValue(attribute.Property, out var value) && value is >= 1 and <= 20)
            .ToDictionary(attribute => attribute.Name, attribute => values[attribute.Property]!.Value);
    }
}
