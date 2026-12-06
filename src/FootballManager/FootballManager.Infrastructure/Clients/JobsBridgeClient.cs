using FootballManager.Application.Interfaces;
using FootballManager.Domain.Jobs;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Jobs;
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

        var profile = (await manager).Values.Adapt<ManagerProfile>();
        profile.Attributes = Rated((await attributes).Values);
        profile.Career = (await history).Items.Select(entry => entry.Values).ToList().Adapt<List<ManagerCareerEntry>>();

        var page = await jobs;
        return new JobMarket
        {
            Manager = profile,
            Applied = (await manager).Values.Applied,
            TotalAvailable = page.Total ?? page.Count,
            Jobs = page.Items.Select(job => job.Values).ToList().Adapt<List<AvailableJob>>()
        };
    }

    // Keeps the attributes the game answered (1 to 20), by the profile's names and in its order.
    private static Dictionary<string, int> Rated(Dictionary<string, int?> values)
    {
        return JobsConstants.Attributes
            .Where(attribute => values.TryGetValue(attribute.Property, out var value) && value is >= 1 and <= 20)
            .ToDictionary(attribute => attribute.Name, attribute => values[attribute.Property]!.Value);
    }
}
