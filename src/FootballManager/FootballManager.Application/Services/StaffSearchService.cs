using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Staff;

namespace FootballManager.Application.Services;

public interface IStaffSearchService
{
    /// <summary>
    /// Checks a staff search; runs it in the game's staff search screen only when <paramref name="apply"/> is set,
    /// replacing the role, employment and reputation rules it held.
    /// </summary>
    Task<Result<StaffSearchChange>> RunAsync(StaffSearchCriteria criteria, bool apply, CancellationToken cancellationToken = default);

    /// <summary>
    /// The staff search's results, best for the job first, beside the club's own staff in it: at most
    /// <paramref name="limit"/>, all attributes too when <paramref name="includeAttributes"/> is set.
    /// </summary>
    Task<Result<StaffCandidates>> GetCandidatesAsync(int limit, bool includeAttributes, CancellationToken cancellationToken = default);
}

// Runs the game's staff search and ranks what it finds for the job searched for. The search screen is the user's own:
// a dry run reads what it holds, so the user knows what a run would replace.
public class StaffSearchService(IStaffSearchGameClient search, IStaffGameClient staff) : IStaffSearchService
{
    // The search lists people by name, not merit: this many are read and ranked before the best are given.
    public const int MaxRead = 400;
    public const int MaxLimit = 100;

    public async Task<Result<StaffSearchChange>> RunAsync(
        StaffSearchCriteria criteria, bool apply, CancellationToken cancellationToken = default)
    {
        try
        {
            var change = new StaffSearchChange
            {
                Applied = apply, Before = await search.GetFiltersAsync(cancellationToken), Planned = criteria
            };

            if (!apply)
            {
                return Result.Ok(change);
            }

            await search.RunAsync(criteria, change.Before, cancellationToken);

            // Reading the results' count lets the search run to the end; its filters are read back after.
            var (total, _) = await search.GetCandidatesAsync(0, cancellationToken);
            change.Total = total;
            change.After = await search.GetFiltersAsync(cancellationToken);
            change.Notes.AddRange(Differences(criteria, change.After));
            return Result.Ok(change);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<StaffSearchChange>(new GameUnavailableError(exception.Message));
        }
        catch (GameRejectedException exception)
        {
            return Result.Fail<StaffSearchChange>(new ValidationError("game", [exception.Message]));
        }
    }

    public async Task<Result<StaffCandidates>> GetCandidatesAsync(
        int limit, bool includeAttributes, CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > MaxLimit)
        {
            return Result.Fail<StaffCandidates>(new ValidationError("limit", [$"Between 1 and {MaxLimit}."]));
        }

        try
        {
            var filters = await search.GetFiltersAsync(cancellationToken);
            var (total, found) = await search.GetCandidatesAsync(MaxRead, cancellationToken);
            var current = filters.Role is not null ? (await staff.GetStaffAsync(cancellationToken))?.Staff ?? [] : [];

            return Result.Ok(Rank(filters, total, found, current, limit, includeAttributes));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<StaffCandidates>(new GameUnavailableError(exception.Message));
        }
        catch (GameRejectedException exception)
        {
            return Result.Fail<StaffCandidates>(new ValidationError("game", [exception.Message]));
        }
    }

    /// <summary>
    /// Rates each person found, and the club's own staff in the job, on the job's key attributes; best first, then the
    /// better known. Without a role there's nothing to rate on, and the search's own order stays.
    /// </summary>
    public static StaffCandidates Rank(
        StaffSearchFilters filters, int total, IReadOnlyList<StaffCandidate> found, IEnumerable<StaffMember> staff,
        int limit, bool includeAttributes)
    {
        var keys = filters.Role is { } role ? StaffJobs.KeyAttributes[role] : [];

        var current = staff
            .Where(member => !member.IsUser && StaffJobs.IsJob(member.Job, filters.RoleName))
            .Select(member =>
            {
                var (key, score) = StaffJobs.Rate(member.Attributes, keys);
                return new StaffIncumbent
                {
                    Name = member.Name, Job = member.Job, Wage = member.Contract?.Wage, KeyAttributes = key, KeyScore = score
                };
            })
            .OrderByDescending(member => member.KeyScore)
            .ToList();
        var holder = current.FirstOrDefault(member => member.KeyScore is not null);
        var best = holder?.KeyScore;

        foreach (var candidate in found)
        {
            (candidate.KeyAttributes, candidate.KeyScore) = StaffJobs.Rate(candidate.Attributes, keys);
            candidate.BetterThanCurrent = filters.Role is null || candidate.KeyScore is null
                ? null
                : best is null || candidate.KeyScore > best;

            candidate.Advice = filters.Role is null ? null : Advice(candidate, holder, filters.RoleName);

            if (!includeAttributes)
            {
                candidate.Attributes = null;
            }
        }

        var ranked = keys.Length > 0
            ? found.OrderByDescending(candidate => candidate.KeyScore ?? -1).ThenByDescending(candidate => candidate.Reputation ?? -1)
            : found.AsEnumerable();

        return new StaffCandidates
        {
            Filters = filters,
            Total = total,
            KeyAttributes = [.. keys],
            Current = current,
            WageToBeat = holder?.Wage,
            Candidates = ranked.Take(limit).ToList()
        };
    }

    // Within this of the club's best, a candidate is about as good: worth having only if he costs less.
    public const decimal AboutAsGood = 0.5m;

    /// <summary>
    /// A candidate against the club's best in the job: better, and worth up to that one's wage; about as good, and
    /// worth it only for less; filling the job when it's vacant; nothing when he's worse.
    /// </summary>
    public static string? Advice(StaffCandidate candidate, StaffIncumbent? holder, string? roleName)
    {
        if (candidate.KeyScore is not { } score)
        {
            return null;
        }

        if (holder?.KeyScore is not { } best)
        {
            return $"The club has no {roleName ?? "one in the job"}: he fills a vacant job, at whatever the budget allows.";
        }

        var pay = Paid(holder.Wage) is { } wage
            ? $"{wage}, what {holder.Name} is paid now"
            : $"nothing: {holder.Name} is unpaid";

        if (score > best + AboutAsGood)
        {
            return $"Better than {holder.Name} ({score} against {best}): worth hiring for up to {pay}.";
        }

        return Math.Abs(score - best) <= AboutAsGood
            ? $"About as good as {holder.Name} ({score} against {best}): worth it only for less than {pay}, as a saving."
            : null;
    }

    // A wage as the game writes it, or null when it isn't one ("N/A", "$0").
    private static string? Paid(string? wage)
    {
        return string.IsNullOrWhiteSpace(wage) || !wage.Any(char.IsDigit) || wage.All(c => !char.IsDigit(c) || c == '0')
            ? null
            : wage;
    }

    // What the game holds that differs from what was asked: it can quietly leave a step out.
    private static IEnumerable<string> Differences(StaffSearchCriteria criteria, StaffSearchFilters after)
    {
        if (after.Role != criteria.Role)
        {
            yield return $"The game's role is {after.RoleName ?? "any"}, not {criteria.Role?.ToString() ?? "any"}.";
        }

        if (after.OutOfWorkOnly != criteria.OutOfWorkOnly)
        {
            yield return criteria.OutOfWorkOnly
                ? "The game didn't keep the search to people out of work."
                : $"The game still filters on employment ({after.Employment ?? "out of work"}).";
        }

        if (after.MinReputation != criteria.MinReputation)
        {
            yield return $"The game's minimum reputation is {after.MinReputation?.ToString() ?? "none"}.";
        }

        if (after.OtherConditions > 0)
        {
            yield return $"The search also holds {after.OtherConditions} condition(s) set in the game's filter editor, which stay.";
        }
    }
}
