using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Staff;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Dtos.StaffSearch;

namespace FootballManager.Infrastructure.Clients;

// The game's staff search, through the plugin, as its search screen works it: the rules are edited in a filter session
// (stored, changed, then applied, which runs the search again), each rule kept bound while its event goes. Unlike the
// player search's, its reset leaves the rules as they are, so each is switched on or off.
internal sealed partial class StaffSearchBridgeClient(GameBridge bridge) : IStaffSearchGameClient
{
    // The search runs in steps as its list is read: its size is read until it holds steady.
    private const int SearchSteps = 10;
    private static readonly TimeSpan SearchStepPause = TimeSpan.FromMilliseconds(500);

    private const string NotOpen =
        "The game hasn't built its staff search yet: open it once in the game (Staff, then Staff Search), then try again.";

    public async Task<StaffSearchFilters> GetFiltersAsync(CancellationToken cancellationToken = default)
    {
        var role = ReadRuleAsync(StaffSearchConstants.RoleRule, cancellationToken);
        var employment = ReadRuleAsync(StaffSearchConstants.EmploymentRule, cancellationToken);
        var reputation = ReadRuleAsync(StaffSearchConstants.ReputationRule, cancellationToken);
        var state = Answered(() => bridge.GetRecordAsync<BridgeStaffSearchStateDto>(
            OnSearch().Base(StaffSearchConstants.Search).Props([StaffSearchConstants.EditFilterLabel]), cancellationToken));

        await Task.WhenAll(role, employment, reputation, state);

        return Filters(await role, await employment, await reputation, (await state).Values.EditFilterLabel);
    }

    public async Task RunAsync(StaffSearchCriteria criteria, StaffSearchFilters current, CancellationToken cancellationToken = default)
    {
        await SearchEventAsync(PlayerSearchConstants.StoreEvent, null, cancellationToken);

        try
        {
            await RuleAsync(StaffSearchConstants.RoleRule,
                criteria.Role is { } role ? StaffSearchConstants.RoleIds[role] : null, cancellationToken);
            await RuleAsync(StaffSearchConstants.EmploymentRule,
                criteria.OutOfWorkOnly ? StaffSearchConstants.OutOfWork : null, cancellationToken);
            await RuleAsync(StaffSearchConstants.ReputationRule,
                criteria.MinReputation is { } reputation ? StaffSearchConstants.ReputationIds[reputation] : null, cancellationToken);
            await SearchEventAsync(PlayerSearchConstants.RestoreEvent, "true", cancellationToken);
        }
        catch
        {
            // The stored rules back, as they were.
            await SearchEventAsync(PlayerSearchConstants.RestoreEvent, "false", CancellationToken.None);
            throw;
        }
    }

    public async Task<(int Total, List<StaffCandidate> Candidates)> GetCandidatesAsync(
        int limit, CancellationToken cancellationToken = default)
    {
        await FinishSearchAsync(cancellationToken);

        var list = await Answered(() => bridge.GetListAsync<BridgeStaffCandidateDto>(
            OnSearch().List(StaffSearchConstants.Results).Take(limit).Props(StaffSearchConstants.CandidateProperties),
            cancellationToken, gapsExpected: true));

        var candidates = list.Items
            .Select(item => item.Values)
            .Where(person => person.Id is not null && !string.IsNullOrWhiteSpace(person.Name))
            .Select(Candidate)
            .ToList();

        return (list.Total ?? list.Count, candidates);
    }

    /// <summary>What the search filters on, from its three rules and the count of conditions it holds.</summary>
    internal static StaffSearchFilters Filters(
        BridgeSearchRuleDto role, BridgeSearchRuleDto employment, BridgeSearchRuleDto reputation, string? editLabel)
    {
        var roleId = role.Enabled == true ? (long?)role.Value?.Id : null;
        var employmentId = employment.Enabled == true ? (long?)employment.Value?.Id : null;
        var reputationId = reputation.Enabled == true ? (long?)reputation.Value?.Id : null;

        var filters = new StaffSearchFilters
        {
            Role = StaffSearchConstants.RoleIds.Where(pair => pair.Value == roleId).Select(pair => (StaffSearchRole?)pair.Key).FirstOrDefault(),
            RoleName = roleId is > 0 ? role.Value?.Name : null,
            OutOfWorkOnly = employmentId == StaffSearchConstants.OutOfWork,
            Employment = employmentId is > 0 && employmentId != StaffSearchConstants.OutOfWork ? employment.Value?.Name : null,
            MinReputation = StaffSearchConstants.ReputationIds.Where(pair => pair.Value == reputationId)
                .Select(pair => (StaffReputation?)pair.Key).FirstOrDefault()
        };

        // Only a rule with a real value counts as one of the filter's conditions.
        var shown = new[] { roleId is > 0, employmentId is > 0, filters.MinReputation is not null }.Count(on => on);
        filters.OtherConditions = Math.Max(0, Conditions(editLabel) - shown);
        return filters;
    }

    /// <summary>The number in "Edit Search (3)"; none without one.</summary>
    internal static int Conditions(string? editLabel)
    {
        var match = editLabel is null ? Match.Empty : ConditionCount().Match(editLabel);
        return match.Success ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
    }

    /// <summary>A person found, with the attributes the game rates him on (1 to 20), grouped as get_staff gives them.</summary>
    internal static StaffCandidate Candidate(BridgeStaffCandidateDto person)
    {
        var attributes = StaffConstants.Attributes
            .Select(attribute => (attribute.Group, attribute.Name,
                Value: person.Attributes.TryGetValue(attribute.Property, out var value) && value.ValueKind == JsonValueKind.Number
                    ? value.GetInt32()
                    : 0))
            .Where(attribute => attribute.Value is >= 1 and <= 20)
            .GroupBy(attribute => attribute.Group)
            .ToDictionary(group => group.Key, group => group.ToDictionary(attribute => attribute.Name, attribute => attribute.Value));

        return new StaffCandidate
        {
            Id = person.Id ?? 0,
            Name = person.Name ?? string.Empty,
            Age = person.Age,
            Job = person.Job,
            Club = person.IsUnemployed == true ? null : person.Club,
            IsOutOfWork = person.IsUnemployed == true,
            Reputation = person.Reputation,
            Attributes = attributes
        };
    }

    // A rule switched on with its value, or off.
    private async Task RuleAsync(string rule, long? value, CancellationToken cancellationToken)
    {
        await RuleEventAsync(rule, PlayerSearchConstants.EnableEvent, value is null ? "false" : "true", cancellationToken);

        if (value is { } id)
        {
            await RuleEventAsync(rule, PlayerSearchConstants.ValueEvent, $"u:{id.ToString(CultureInfo.InvariantCulture)}", cancellationToken);
        }
    }

    private async Task FinishSearchAsync(CancellationToken cancellationToken)
    {
        var size = OnSearch().List(StaffSearchConstants.Results).Take(0).Props([GameConstants.UniqueId]);
        int? previous = null;

        for (var read = 0; read < SearchSteps; read++)
        {
            var list = await Answered(() => bridge.GetListAsync<BridgeStaffCandidateDto>(size, cancellationToken, gapsExpected: true));
            var total = list.Total ?? list.Count;

            if (total == previous)
            {
                return;
            }

            previous = total;
            await Task.Delay(SearchStepPause, cancellationToken);
        }
    }

    private Task<BridgeSearchRuleDto> ReadRuleAsync(string rule, CancellationToken cancellationToken)
    {
        return Answered(async () => (await bridge.GetRecordAsync<BridgeSearchRuleDto>(
            OnSearch().Base(rule).Props([PlayerSearchConstants.Enabled, PlayerSearchConstants.Name, PlayerSearchConstants.Value]),
            cancellationToken)).Values);
    }

    private Task SearchEventAsync(string searchEvent, string? data, CancellationToken cancellationToken)
    {
        return bridge.WriteAsync<JsonElement>(
            OnSearch().Base(StaffSearchConstants.Search)
                .ToWrite("/native", ("event", searchEvent), data is null ? ("data", "null") : ("field", $"Data:{data}"), ("template", "none")),
            cancellationToken);
    }

    private Task RuleEventAsync(string rule, string ruleEvent, string data, CancellationToken cancellationToken)
    {
        return bridge.WriteAsync<JsonElement>(
            OnSearch().Base(rule).ToWrite("/native",
                ("event", ruleEvent), ("field", $"Data:{data}"), ("template", "none"), ("hold", PlayerSearchConstants.HoldMs)),
            cancellationToken);
    }

    // The search, on the user's manager with his team, as its screen reads it.
    private static BridgeQuery OnSearch()
    {
        return BridgeQuery.FromHuman().Context(ScoutingConstants.SearchType, StaffSearchConstants.SearchType).WithHumanAndTeam();
    }

    // The game doesn't send the search's data until its screen has built it: that read times out.
    private static async Task<T> Answered<T>(Func<Task<T>> read)
    {
        try
        {
            return await read();
        }
        catch (GameUnavailableException exception) when (exception.Message.Contains("didn't send", StringComparison.Ordinal))
        {
            throw new GameRejectedException(NotOpen);
        }
    }

    [GeneratedRegex(@"\((\d+)\)")]
    private static partial Regex ConditionCount();
}
